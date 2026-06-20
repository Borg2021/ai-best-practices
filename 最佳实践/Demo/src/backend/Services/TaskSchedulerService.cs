using Microsoft.Extensions.Logging;
using StackerCraneMS.Models.Domain;
using StackerCraneMS.Services.PlcDrivers;

namespace StackerCraneMS.Services;

/// <summary>
/// 任务调度服务 — 负责堆垛机分配与指令下发。
/// 唯一入口 AssignAndExecuteAsync，禁止绕过分层直接操作。
/// </summary>
public class TaskSchedulerService
{
    private readonly AppDbContext _db;
    private readonly PathPlannerService _pathPlanner;
    private readonly IPlcDriver _plcDriver;
    private readonly ILogger<TaskSchedulerService> _logger;
    private readonly SemaphoreSlim _lock = new(1, 1);

    private const int MAX_RETRY_COUNT = 3;
    private const int RETRY_DELAY_MS = 2000;
    private const int MESSAGE_TIMEOUT_MS = 30000;

    public TaskSchedulerService(
        AppDbContext db,
        PathPlannerService pathPlanner,
        IPlcDriver plcDriver,
        ILogger<TaskSchedulerService> logger)
    {
        _db = db;
        _pathPlanner = pathPlanner;
        _plcDriver = plcDriver;
        _logger = logger;
    }

    /// <summary>
    /// 创建任务并立即尝试分配执行。持久化 + 调度一气呵成，
    /// 保证 Controller 不直接访问 DbContext。
    /// </summary>
    /// <param name="task">新建的 TaskEntity（尚未持久化）</param>
    public async Task CreateAndAssignAsync(TaskEntity task)
    {
        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();
        await AssignAndExecuteAsync(task);
    }

    /// <summary>
    /// 按 ID 查询任务（读操作）
    /// </summary>
    public async Task<TaskEntity?> GetTaskAsync(int id)
        => await _db.Tasks.FindAsync(id);

    /// <summary>
    /// 取消任务（仅 Queued 状态可取消）
    /// </summary>
    /// <exception cref="KeyNotFoundException">任务不存在</exception>
    /// <exception cref="InvalidOperationException">任务状态不是 Queued</exception>
    public async Task CancelTaskAsync(int id)
    {
        var task = await _db.Tasks.FindAsync(id)
            ?? throw new KeyNotFoundException($"任务 {id} 不存在");

        if (task.Status != TaskStatus.Queued)
            throw new InvalidOperationException(
                $"任务 {id} 当前状态为 {task.Status}，仅 Queued 状态可取消");

        task.Status = TaskStatus.Cancelled;
        await _db.SaveChangesAsync();
    }

    /// <summary>
    /// 分配堆垛机并执行任务。按最近原则（同巷道优先）选择空闲堆垛机，
    /// 计算最优路径后下发 PLC 指令。如所有堆垛机繁忙，任务保持 Queued。
    /// 同一时间只允许一个任务进入分配流程（SemaphoreSlim 保证互斥）。
    /// </summary>
    /// <param name="task">待分配的搬运任务，状态必须为 Queued</param>
    /// <param name="ct">取消令牌，可用于取消正在重试的任务</param>
    /// <returns>无返回值。成功时 task.Status = Running；全忙 task 保持 Queued</returns>
    /// <exception cref="InvalidOperationException">
    /// task.Status != Queued 时抛出，或 PLC 指令 3 次重试均失败时抛出
    /// </exception>
    /// <exception cref="OperationCanceledException">ct 触发取消时抛出</exception>
    public async Task AssignAndExecuteAsync(TaskEntity task, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        if (task.Status != TaskStatus.Queued)
            throw new InvalidOperationException(
                $"任务 {task.Id} 状态为 {task.Status}，只有 Queued 状态的任务可分配");

        await _lock.WaitAsync(ct);
        try
        {
            // 1. 找最近空闲堆垛机（同巷道优先）
            var onlineStackers = _db.Stackers
                .Where(s => s.IsOnline && s.Mode == StackerMode.Auto
                    && s.Status == StackerStatus.Idle)
                .ToList();

            if (onlineStackers.Count == 0)
            {
                _logger.LogInformation("任务 {TaskId} 无可用堆垛机，保持排队", task.Id);
                return;
            }

            var bestStacker = onlineStackers
                .OrderBy(s => SameAisle(s, task) ? 0 : 1)   // 同巷道加权
                .ThenBy(s => Distance(s, task.FromRow, task.FromCol))
                .First();

            // 2. 分配
            task.StackerId = bestStacker.Id;

            // 3. 计算路径
            var path = _pathPlanner.CalculatePath(
                bestStacker.CurrentRow, bestStacker.CurrentCol, bestStacker.CurrentLayer,
                task.FromRow, task.FromCol, task.FromLayer,
                task.ToRow, task.ToCol, task.ToLayer);

            // 4. 下发指令（带重试）
            var retries = 0;
            while (retries < MAX_RETRY_COUNT)
            {
                ct.ThrowIfCancellationRequested();

                try
                {
                    var command = new PlcCommand("Move", task.ToRow, task.ToCol, task.ToLayer, null);
                    await _plcDriver.SendCommandAsync(bestStacker.PlcIp, command);
                    _logger.LogInformation("任务 {TaskId} 指令下发成功", task.Id);
                    break;
                }
                catch (Exception ex)
                {
                    retries++;
                    task.RetryCount = retries;
                    _logger.LogWarning(ex, "任务 {TaskId} 第 {Retry}/{Max} 次重试",
                        task.Id, retries, MAX_RETRY_COUNT);

                    if (retries >= MAX_RETRY_COUNT)
                    {
                        task.Status = TaskStatus.Failed;
                        _logger.LogError("任务 {TaskId} {Max} 次重试失败，标记为 Failed", task.Id, MAX_RETRY_COUNT);
                        throw new InvalidOperationException(
                            $"任务 {task.Id} 指令下发失败，已重试 {MAX_RETRY_COUNT} 次", ex);
                    }

                    await Task.Delay(RETRY_DELAY_MS, ct);
                }
            }

            task.Status = TaskStatus.Running;
            await _db.SaveChangesAsync(ct);
        }
        finally
        {
            _lock.Release();
        }
    }

    /// <summary>
    /// 判断堆垛机是否与任务在同一巷道（同列即同巷道）
    /// </summary>
    private static bool SameAisle(Stacker s, TaskEntity task)
        => Math.Abs(s.CurrentCol - task.FromCol) < 0.01f;

    /// <summary>
    /// 计算堆垛机到目标坐标的欧几里得距离：√((Δrow)² + (Δcol)²)
    /// </summary>
    private static double Distance(Stacker s, float row, float col)
        => Math.Sqrt(Math.Pow(s.CurrentRow - row, 2) + Math.Pow(s.CurrentCol - col, 2));
}
