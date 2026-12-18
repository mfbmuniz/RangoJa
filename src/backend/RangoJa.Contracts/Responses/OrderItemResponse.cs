using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Responses;

public sealed class OrderItemResponse
{
    public long Id
    {
        get; set;
    }
    public long OrderId
    {
        get; set;
    }
    public long RestaurantMenuItemId
    {
        get; set;
    }
    public int Quantity
    {
        get; set;
    }
    public decimal UnitPrice
    {
        get; set;
    }
    public decimal Subtotal
    {
        get; set;
    }
    public string? Observations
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
