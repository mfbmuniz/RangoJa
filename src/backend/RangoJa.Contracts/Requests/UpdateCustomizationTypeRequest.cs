using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Requests;

public sealed class UpdateCustomizationTypeRequest
{
    [Required, StringLength(200)]
    public string Code { get; set; } = string.Empty;

    [StringLength(4000)]
    public string? Description
    {
        get; set;
    }

}
