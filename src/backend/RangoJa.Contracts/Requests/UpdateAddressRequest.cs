using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Requests;

public sealed class UpdateAddressRequest
{
    [Range(1, long.MaxValue)]
    public long CityId
    {
        get; set;
    }

    [Required, StringLength(200)]
    public string Street { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Number { get; set; } = string.Empty;
    public string? AdditionalInfo
    {
        get; set;
    }

    [Required, StringLength(200)]
    public string Neighborhood { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string PostalCode { get; set; } = string.Empty;
    public double? Latitude
    {
        get; set;
    }
    public double? Longitude
    {
        get; set;
    }
    public string? Description
    {
        get; set;
    }
}
