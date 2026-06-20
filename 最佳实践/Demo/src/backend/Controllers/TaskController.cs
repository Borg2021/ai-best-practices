using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StackerCraneMS.Models.Domain;
using StackerCraneMS.Models.DTO;

namespace StackerCraneMS.Controllers;

/// <summary>
/// 任务管理 API 控制器。
/// 只做参数校验和调用 Service，不直接访问 DbContext。
/// </summary>
[ApiController]
[Route("api/tasks")]
[Authorize]
public class TaskController : ControllerBase
{
    private readonly TaskSchedulerService _scheduler;
    private readonly ILogger<TaskController> _logger;

    public TaskController(
        TaskSchedulerService scheduler,
        ILogger<TaskController> logger)
    {
        _scheduler = scheduler;
        _logger = logger;
    }

    /// <summary>
    /// 创建搬运任务。Admin 或 Operator 角色可调用。
    /// 数据库操作全部委托给 TaskSchedulerService，Controller 不直接访问 DbContext。
    /// </summary>
    /// <param name="req">任务创建请求</param>
    /// <returns>创建成功的任务 ID 及分配的堆垛机（全忙时 assignedStacker 为 null）</returns>
    [HttpPost]
    [Authorize(Roles = "Admin,Operator")]
    public async Task<ActionResult<ApiResponse<object>>> CreateTask(
        [FromBody] TaskCreateRequest req)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage);
            return BadRequest(new ApiResponse<object>
            {
                Code = 400,
                Message = $"参数校验失败：{string.Join("; ", errors)}"
            });
        }

        // DTO → 领域实体转换（纯映射，不访问数据库）
        var task = new TaskEntity
        {
            WmsTaskId = req.WmsTaskId,
            Type = Enum.Parse<TaskType>(req.Type),
            FromRow = req.FromRow,
            FromCol = req.FromCol,
            FromLayer = req.FromLayer,
            ToRow = req.ToRow,
            ToCol = req.ToCol,
            ToLayer = req.ToLayer,
            Priority = Enum.Parse<TaskPriority>(req.Priority),
            Status = TaskStatus.Queued,
            CreatedAt = DateTime.UtcNow
        };

        // 数据库持久化 + 调度分配 全部在 Service 中完成
        await _scheduler.CreateAndAssignAsync(task);

        return CreatedAtAction(nameof(GetTask), new { id = task.Id },
            new ApiResponse<object>
            {
                Code = 201,
                Message = task.StackerId != null ? "任务已创建并分配" : "任务已创建，等待分配",
                Data = new { taskId = task.Id, assignedStacker = task.StackerId }
            });
    }

    /// <summary>
    /// 查询任务详情
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<TaskEntity>>> GetTask(int id)
    {
        var task = await _scheduler.GetTaskAsync(id);
        if (task == null)
            return NotFound(new ApiResponse<TaskEntity> { Code = 404, Message = $"任务 {id} 不存在" });

        return Ok(new ApiResponse<TaskEntity> { Code = 200, Data = task });
    }

    /// <summary>
    /// 取消任务（仅 Queued 状态）
    /// </summary>
    [HttpPost("{id}/cancel")]
    [Authorize(Roles = "Admin,Operator")]
    public async Task<ActionResult<ApiResponse<object>>> CancelTask(int id)
    {
        try
        {
            await _scheduler.CancelTaskAsync(id);
            return Ok(new ApiResponse<object> { Code = 200, Message = $"任务 {id} 已取消" });
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new ApiResponse<object> { Code = 404, Message = $"任务 {id} 不存在" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ApiResponse<object> { Code = 400, Message = ex.Message });
        }
    }
}
