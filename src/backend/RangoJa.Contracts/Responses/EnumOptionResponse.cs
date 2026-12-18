using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Responses;

public sealed class EnumOptionResponse
{
    public int Value
    {
        get; set;
    }

    public string Name { get; set; } = string.Empty;

}
