using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Requests;

public sealed class CreateCityRequest
{
    [Range(1, long.MaxValue)]
    public long StateId
    {
        get; set;
    }

    [Required, StringLength(200)]
    public string Name { get; set; } = string.Empty;
    public string? Acronym
    {
        get; set;
    }

    [Required, StringLength(200)]
    public string IBGE { get; set; } = string.Empty;
    public string? Description
    {
        get; set;
    }
}
