using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Requests;

public sealed class CreateOrderRequest
{
    [Range(1, long.MaxValue)]
    public long RestaurantId
    {
        get; set;
    }

    public long? SalesChannelId
    {
        get; set;
    }

    public long? CustomerId
    {
        get; set;
    }

    [Required, MinLength(1)]
    public List<CreateOrderItemRequest> Items { get; set; } = [];

    [StringLength(4000)]
    public string? Observations
    {
        get; set;
    }

    public OrderDeliveryRequest? Delivery
    {
        get; set;
    }

    public OrderPaymentRequest? Payment
    {
        get; set;
    }

}
