using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Requests;

public sealed class CreateOrderItemRequest
{
    [Range(1, long.MaxValue)]
    public long RestaurantMenuItemId
    {
        get; set;
    }

    [Range(1, int.MaxValue)]
    public int Quantity
    {
        get; set;
    }

    [StringLength(4000)]
    public string? Observations
    {
        get; set;
    }

    public List<long> RemovedIngredientIds { get; set; } = [];

    public List<OrderItemIngredientRequest> AdditionalIngredients { get; set; } = [];

}
