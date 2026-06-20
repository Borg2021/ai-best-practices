using StackerCraneMS.Models.Domain;

namespace StackerCraneMS.Services.PlcDrivers;

/// <summary>
/// PLC 驱动抽象接口。所有 PLC 通信（S7 / OPC UA / Modbus）必须实现此接口。
/// </summary>
public interface IPlcDriver
{
    /// <summary>
    /// 连接 PLC
    /// </summary>
    /// <param name="ipAddress">PLC IP 地址</param>
    /// <returns>连接是否成功</returns>
    Task<bool> ConnectAsync(string ipAddress);

    /// <summary>
    /// 读取堆垛机当前状态
    /// </summary>
    /// <param name="ipAddress">PLC IP 地址</param>
    /// <returns>堆垛机实时状态</returns>
    Task<PlcStatus> ReadStatusAsync(string ipAddress);

    /// <summary>
    /// 下发指令到堆垛机
    /// </summary>
    /// <param name="ipAddress">PLC IP 地址</param>
    /// <param name="command">指令对象（含指令类型和参数）</param>
    /// <returns>指令是否下发成功</returns>
    Task<bool> SendCommandAsync(string ipAddress, PlcCommand command);
}

/// <summary>
/// PLC 返回的堆垛机实时状态快照
/// </summary>
public record PlcStatus(
    float CurrentRow,
    float CurrentCol,
    int CurrentLayer,
    float LoadWeight,
    float Speed,
    float Temperature,
    int ErrorCode,
    bool IsOnline
);

/// <summary>
/// 下发到 PLC 的指令
/// </summary>
public record PlcCommand(
    string CommandType,    // Move / Pickup / Place / EmergencyStop / Home / Inch
    float? TargetRow,
    float? TargetCol,
    int? TargetLayer,
    float? Speed           // 可选速度覆盖（如限速场景）
);
