using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Requests;

public sealed class OrderItemIngredientRequest
{
    [Range(1, long.MaxValue)]
    public long IngredientItemId
    {
        get; set;
    }

    public decimal Quantity
    {
        get; set;
    }

}
