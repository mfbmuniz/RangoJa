using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Responses;

public sealed class OrderItemDetailsResponse
{
    public OrderItemResponse Item { get; set; } = null!;

    public IReadOnlyList<OrderItemComponentResponse> Components { get; set; } = [];

}
