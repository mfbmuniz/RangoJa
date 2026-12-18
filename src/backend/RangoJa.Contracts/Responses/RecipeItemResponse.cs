using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Responses;

public sealed class RecipeItemResponse
{
    public long Id
    {
        get; set;
    }
    public long MenuItemId
    {
        get; set;
    }
    public long IngredientItemId
    {
        get; set;
    }
    public decimal Quantity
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
