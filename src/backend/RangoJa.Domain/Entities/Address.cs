using RangoJa.Domain.Entities.Base;
using RangoJa.Domain.Enums;

namespace RangoJa.Domain.Entities;

public partial class Address : BaseEntity
{
    public long CityId
    {
        get; set;
    }
    public string Street { get; set; } = string.Empty;
    public string Number { get; set; } = string.Empty;
    public string? AdditionalInfo
    {
        get; set;
    }
    public string Neighborhood { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public double? Latitude
    {
        get; set;
    }
    public double? Longitude
    {
        get; set;
    }
}
