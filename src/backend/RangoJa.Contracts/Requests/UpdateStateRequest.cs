using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Requests;

public sealed class UpdateStateRequest
{
    [Range(1, long.MaxValue)]
    public long CountryId
    {
        get; set;
    }

    [Required, StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Acronym { get; set; } = string.Empty;
    public string? Description
    {
        get; set;
    }
}
