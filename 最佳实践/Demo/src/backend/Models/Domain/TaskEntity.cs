namespace StackerCraneMS.Models.Domain;

/// <summary>
/// 堆垛机搬运任务实体
/// </summary>
public class TaskEntity
{
    /// <summary>任务主键</summary>
    public int Id { get; set; }

    /// <summary>分配的堆垛机 ID，排队中为空</summary>
    public int? StackerId { get; set; }

    /// <summary>WMS 原始任务 ID</summary>
    public string WmsTaskId { get; set; } = string.Empty;

    /// <summary>任务类型</summary>
    public TaskType Type { get; set; }

    /// <summary>源坐标 — 行</summary>
    public float FromRow { get; set; }
    /// <summary>源坐标 — 列</summary>
    public float FromCol { get; set; }
    /// <summary>源坐标 — 层</summary>
    public int FromLayer { get; set; }

    /// <summary>目标坐标 — 行</summary>
    public float ToRow { get; set; }
    /// <summary>目标坐标 — 列</summary>
    public float ToCol { get; set; }
    /// <summary>目标坐标 — 层</summary>
    public int ToLayer { get; set; }

    /// <summary>任务优先级</summary>
    public TaskPriority Priority { get; set; } = TaskPriority.Normal;

    /// <summary>任务状态</summary>
    public TaskStatus Status { get; set; } = TaskStatus.Queued;

    /// <summary>实际执行路径（JSON），完成后填充</summary>
    public string? ActualPath { get; set; }

    /// <summary>指令下发重试次数</summary>
    public int RetryCount { get; set; }

    /// <summary>任务创建时间</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>任务完成时间</summary>
    public DateTime? CompletedAt { get; set; }
}

/// <summary>
/// 堆垛机设备实体
/// </summary>
public class Stacker
{
    /// <summary>主键</summary>
    public int Id { get; set; }
    /// <summary>名称，如"3号堆垛机"</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>PLC IP 地址</summary>
    public string PlcIp { get; set; } = string.Empty;
    /// <summary>PLC 协议</summary>
    public string PlcProtocol { get; set; } = "S7";
    /// <summary>当前行</summary>
    public float CurrentRow { get; set; }
    /// <summary>当前列</summary>
    public float CurrentCol { get; set; }
    /// <summary>当前层</summary>
    public int CurrentLayer { get; set; }
    /// <summary>模式</summary>
    public StackerMode Mode { get; set; } = StackerMode.Auto;
    /// <summary>状态</summary>
    public StackerStatus Status { get; set; } = StackerStatus.Idle;
    /// <summary>是否在线</summary>
    public bool IsOnline { get; set; } = true;
    /// <summary>载重（kg）</summary>
    public float LoadWeight { get; set; }
    /// <summary>累计运行小时</summary>
    public int TotalRunHours { get; set; }
    /// <summary>上次保养时间</summary>
    public DateTime? LastMaintenanceAt { get; set; }
}
