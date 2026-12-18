using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Requests;

public sealed class CreateRecipeItemRequest
{
    [Range(1, long.MaxValue)]
    public long MenuItemId
    {
        get; set;
    }

    [Range(1, long.MaxValue)]
    public long IngredientItemId
    {
        get; set;
    }
    public decimal Quantity
    {
        get; set;
    }

    [StringLength(4000)]
    public string? Description
    {
        get; set;
    }
}
