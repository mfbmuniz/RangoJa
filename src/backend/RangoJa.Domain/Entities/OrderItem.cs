using RangoJa.Domain.Entities.Base;
using RangoJa.Domain.Enums;

namespace RangoJa.Domain.Entities;

public partial class OrderItem : BaseEntity
{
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
}
