namespace StackerCraneMS.Models.Domain;

/// <summary>任务类型</summary>
public enum TaskType
{
    /// <summary>取货</summary>
    Pickup,
    /// <summary>放货</summary>
    Place
}

/// <summary>任务优先级</summary>
public enum TaskPriority
{
    /// <summary>普通</summary>
    Normal,
    /// <summary>紧急（可抢占）</summary>
    Urgent,
    /// <summary>特急（立即执行）</summary>
    Critical
}

/// <summary>任务状态</summary>
public enum TaskStatus
{
    /// <summary>排队中</summary>
    Queued,
    /// <summary>执行中</summary>
    Running,
    /// <summary>已完成</summary>
    Completed,
    /// <summary>已失败</summary>
    Failed,
    /// <summary>已暂停</summary>
    Paused,
    /// <summary>人工中止</summary>
    Aborted,
    /// <summary>已取消</summary>
    Cancelled
}

/// <summary>堆垛机模式</summary>
public enum StackerMode
{
    /// <summary>自动</summary>
    Auto,
    /// <summary>手动</summary>
    Manual
}

/// <summary>堆垛机状态</summary>
public enum StackerStatus
{
    /// <summary>空闲</summary>
    Idle,
    /// <summary>执行中</summary>
    Running,
    /// <summary>暂停</summary>
    Paused,
    /// <summary>故障</summary>
    Error,
    /// <summary>急停</summary>
    EmergencyStop,
    /// <summary>离线</summary>
    Offline
}
