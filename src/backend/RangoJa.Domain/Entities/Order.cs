using RangoJa.Domain.Entities.Base;
using RangoJa.Domain.Enums;

namespace RangoJa.Domain.Entities;

public partial class Order : BaseEntity
{
    public long UserId
    {
        get; set;
    }
    public long RestaurantId
    {
        get; set;
    }
    public long SalesChannelId
    {
        get; set;
    }
    public long OrderStatusId
    {
        get; set;
    }
    public string OrderUniqueIdentifier { get; set; } = string.Empty;
    public DateTime OrderDate
    {
        get; set;
    }
    public decimal Subtotal
    {
        get; set;
    }
    public decimal ServiceTax
    {
        get; set;
    }
    public decimal ServiceAttendanceFee
    {
        get; set;
    }
    public decimal DiscountValue
    {
        get; set;
    }
    public decimal TotalPrice
    {
        get; set;
    }
    public string? Observations
    {
        get; set;
    }
}
