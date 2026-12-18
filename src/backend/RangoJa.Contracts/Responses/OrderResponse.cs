using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Responses;

public sealed class OrderResponse
{
    public long Id
    {
        get; set;
    }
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
