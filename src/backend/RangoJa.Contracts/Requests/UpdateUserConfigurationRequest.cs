using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Requests;

public sealed class UpdateUserConfigurationRequest
{
    [Range(1, long.MaxValue)]
    public long UserId
    {
        get; set;
    }

    [Required, StringLength(200)]
    public string Key { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Value { get; set; } = string.Empty;

    [StringLength(4000)]
    public string? Description
    {
        get; set;
    }
}
