using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Responses;

public sealed class OrderDetailsResponse
{
    public OrderResponse Order { get; set; } = null!;

    public IReadOnlyList<OrderItemDetailsResponse> Items { get; set; } = [];

    public PaymentResponse? Payment
    {
        get; set;
    }

    public DeliveryResponse? Delivery
    {
        get; set;
    }

}
