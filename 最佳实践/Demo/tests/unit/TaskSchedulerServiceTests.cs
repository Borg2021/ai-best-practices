using Moq;
using Microsoft.Extensions.Logging;
using StackerCraneMS.Models.Domain;
using StackerCraneMS.Services;
using StackerCraneMS.Services.PlcDrivers;

namespace StackerCraneMS.Tests.Unit;

/// <summary>
/// TaskSchedulerService 单元测试 — 覆盖正常流程、边界值、异常流程、并发安全
/// </summary>
public class TaskSchedulerServiceTests
{
    private readonly Mock<AppDbContext> _dbMock;
    private readonly Mock<PathPlannerService> _pathPlannerMock;
    private readonly Mock<IPlcDriver> _plcDriverMock;
    private readonly Mock<ILogger<TaskSchedulerService>> _loggerMock;
    private readonly TaskSchedulerService _sut;

    public TaskSchedulerServiceTests()
    {
        _dbMock = new Mock<AppDbContext>();
        _pathPlannerMock = new Mock<PathPlannerService>();
        _plcDriverMock = new Mock<IPlcDriver>();
        _loggerMock = new Mock<ILogger<TaskSchedulerService>>();
        _sut = new TaskSchedulerService(
            _dbMock.Object, _pathPlannerMock.Object,
            _plcDriverMock.Object, _loggerMock.Object);
    }

    // ===== 正常流程 =====

    [Fact]
    public async Task test_AssignAndExecute_正常分配_任务状态变为Running()
    {
        var stacker = new Stacker
        {
            Id = 1, IsOnline = true, Mode = StackerMode.Auto,
            Status = StackerStatus.Idle, CurrentRow = 0, CurrentCol = 0
        };
        var task = new TaskEntity
        {
            Id = 100, Status = TaskStatus.Queued,
            FromRow = 10, FromCol = 5
        };
        SetupOnlineStackers(stacker);

        await _sut.AssignAndExecuteAsync(task);

        Assert.Equal(TaskStatus.Running, task.Status);
        Assert.Equal(1, task.StackerId);
        _plcDriverMock.Verify(d => d.SendCommandAsync(
            It.IsAny<string>(), It.IsAny<PlcCommand>()), Times.Once);
    }

    [Fact]
    public async Task test_AssignAndExecute_两台空闲_选最近的()
    {
        var stackerA = new Stacker
        {
            Id = 1, IsOnline = true, Mode = StackerMode.Auto,
            Status = StackerStatus.Idle, CurrentRow = 10, CurrentCol = 3
        };
        var stackerB = new Stacker
        {
            Id = 2, IsOnline = true, Mode = StackerMode.Auto,
            Status = StackerStatus.Idle, CurrentRow = 30, CurrentCol = 15
        };
        var task = new TaskEntity
        {
            Id = 100, Status = TaskStatus.Queued,
            FromRow = 10, FromCol = 5
        };
        SetupOnlineStackers(stackerA, stackerB);

        await _sut.AssignAndExecuteAsync(task);

        Assert.Equal(1, task.StackerId);  // 选了近的 A
    }

    [Fact]
    public async Task test_AssignAndExecute_同巷道优先_选同巷道而非更近的()
    {
        var stackerA = new Stacker
        {
            Id = 1, IsOnline = true, Mode = StackerMode.Auto,
            Status = StackerStatus.Idle, CurrentRow = 10, CurrentCol = 5  // 距离 0，同巷道
        };
        var stackerB = new Stacker
        {
            Id = 2, IsOnline = true, Mode = StackerMode.Auto,
            Status = StackerStatus.Idle, CurrentRow = 3, CurrentCol = 0   // 距离更近但不通道
        };
        var task = new TaskEntity
        {
            Id = 100, Status = TaskStatus.Queued,
            FromRow = 10, FromCol = 5
        };
        SetupOnlineStackers(stackerA, stackerB);

        await _sut.AssignAndExecuteAsync(task);

        Assert.Equal(1, task.StackerId);  // 选同巷道的 A
    }

    // ===== 边界值 =====

    [Fact]
    public async Task test_AssignAndExecute_全忙_任务保持Queued不抛异常()
    {
        var stacker = new Stacker
        {
            Id = 1, IsOnline = true, Mode = StackerMode.Auto,
            Status = StackerStatus.Running  // 不是 Idle
        };
        var task = new TaskEntity { Id = 100, Status = TaskStatus.Queued };
        SetupOnlineStackers(stacker);

        var ex = await Record.ExceptionAsync(() => _sut.AssignAndExecuteAsync(task));

        Assert.Null(ex);
        Assert.Equal(TaskStatus.Queued, task.Status);
        _plcDriverMock.Verify(d => d.SendCommandAsync(
            It.IsAny<string>(), It.IsAny<PlcCommand>()), Times.Never);
    }

    [Fact]
    public async Task test_AssignAndExecute_任务非Queued_抛InvalidOperationException()
    {
        var task = new TaskEntity { Id = 100, Status = TaskStatus.Running };
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _sut.AssignAndExecuteAsync(task));
    }

    [Fact]
    public async Task test_AssignAndExecute_无堆垛机在线_保持Queued()
    {
        var task = new TaskEntity { Id = 100, Status = TaskStatus.Queued };
        SetupOnlineStackers(/* 空列表 */);

        await _sut.AssignAndExecuteAsync(task);
        Assert.Equal(TaskStatus.Queued, task.Status);
    }

    // ===== 异常流程 =====

    [Fact]
    public async Task test_AssignAndExecute_PLC三次失败_任务标记Failed()
    {
        var stacker = new Stacker
        {
            Id = 1, IsOnline = true, Mode = StackerMode.Auto,
            Status = StackerStatus.Idle, CurrentRow = 0, CurrentCol = 0
        };
        var task = new TaskEntity
        {
            Id = 100, Status = TaskStatus.Queued,
            FromRow = 10, FromCol = 5
        };
        SetupOnlineStackers(stacker);

        _plcDriverMock
            .Setup(d => d.SendCommandAsync(It.IsAny<string>(), It.IsAny<PlcCommand>()))
            .ThrowsAsync(new TimeoutException("PLC 无响应"));

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _sut.AssignAndExecuteAsync(task));

        Assert.Equal(TaskStatus.Failed, task.Status);
        Assert.Equal(3, task.RetryCount);
        _plcDriverMock.Verify(d => d.SendCommandAsync(
            It.IsAny<string>(), It.IsAny<PlcCommand>()), Times.Exactly(3));
    }

    // ===== 并发安全 =====

    [Fact]
    public async Task test_AssignAndExecute_并发入两个任务_不同时分配同一堆垛机()
    {
        var stacker = new Stacker
        {
            Id = 1, IsOnline = true, Mode = StackerMode.Auto,
            Status = StackerStatus.Idle
        };
        var taskA = new TaskEntity { Id = 100, Status = TaskStatus.Queued };
        var taskB = new TaskEntity { Id = 101, Status = TaskStatus.Queued };
        SetupOnlineStackers(stacker);

        var t1 = _sut.AssignAndExecuteAsync(taskA);
        var t2 = _sut.AssignAndExecuteAsync(taskB);
        await Task.WhenAll(t1, t2);

        var assigned = new[] { taskA, taskB }.Count(t => t.Status == TaskStatus.Running);
        var queued = new[] { taskA, taskB }.Count(t => t.Status == TaskStatus.Queued);
        Assert.Equal(1, assigned);
        Assert.Equal(1, queued);
    }

    // ===== Helper =====

    private void SetupOnlineStackers(params Stacker[] stackers)
    {
        var mockSet = CreateMockDbSet(stackers.AsQueryable());
        _dbMock.Setup(db => db.Stackers).Returns(mockSet.Object);
    }

    private static Mock<DbSet<T>> CreateMockDbSet<T>(IQueryable<T> data) where T : class
    {
        var mockSet = new Mock<DbSet<T>>();
        mockSet.As<IQueryable<T>>().Setup(m => m.Provider).Returns(data.Provider);
        mockSet.As<IQueryable<T>>().Setup(m => m.Expression).Returns(data.Expression);
        mockSet.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(data.ElementType);
        mockSet.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());
        return mockSet;
    }
}
