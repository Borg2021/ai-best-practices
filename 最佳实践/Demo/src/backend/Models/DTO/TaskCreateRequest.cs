using System.ComponentModel.DataAnnotations;

namespace StackerCraneMS.Models.DTO;

/// <summary>
/// 创建任务请求 DTO
/// </summary>
public record TaskCreateRequest(
    [Required(ErrorMessage = "WMS 任务 ID 不能为空")]
    string WmsTaskId,

    [Required(ErrorMessage = "任务类型不能为空")]
    [RegularExpression("^(Pickup|Place)$", ErrorMessage = "任务类型必须是 Pickup 或 Place")]
    string Type,

    [Required]
    [Range(1, 50, ErrorMessage = "起始行必须在 1-50 之间")]
    float FromRow,

    [Required]
    [Range(1, 20, ErrorMessage = "起始列必须在 1-20 之间")]
    float FromCol,

    [Required]
    [Range(1, 10, ErrorMessage = "层必须在 1-10 之间")]
    int FromLayer,

    [Required]
    [Range(1, 50, ErrorMessage = "目标行必须在 1-50 之间")]
    float ToRow,

    [Required]
    [Range(1, 20, ErrorMessage = "目标列必须在 1-20 之间")]
    float ToCol,

    [Required]
    [Range(1, 10, ErrorMessage = "层必须在 1-10 之间")]
    int ToLayer,

    [RegularExpression("^(Normal|Urgent|Critical)$", ErrorMessage = "优先级必须是 Normal、Urgent 或 Critical")]
    string Priority = "Normal"
);
