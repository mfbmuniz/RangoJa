using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Responses;

public sealed class RestaurantInventoryResponse
{
    public long Id
    {
        get; set;
    }
    public long RestaurantId
    {
        get; set;
    }
    public string Name { get; set; } = string.Empty;
    public decimal CurrentQuantity
    {
        get; set;
    }
    public decimal MinimumQuantity
    {
        get; set;
    }
    public decimal ReservedQuantity
    {
        get; set;
    }
    public MeasurementUnit MeasurementUnit
    {
        get; set;
    }
    public string? Description
    {
        get; set;
    }
    public DateTime CreatedAt
    {
        get; set;
    }
    public DateTime? ModifiedAt
    {
        get; set;
    }
    public DateTime? DeletedAt
    {
        get; set;
    }
}
