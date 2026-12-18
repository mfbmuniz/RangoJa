using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Responses;

public sealed class CustomizationTypeResponse
{
    public long Id
    {
        get; set;
    }

    public string Code { get; set; } = string.Empty;

    public string? Description
    {
        get; set;
    }

}
