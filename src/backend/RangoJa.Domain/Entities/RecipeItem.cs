using RangoJa.Domain.Entities.Base;
using RangoJa.Domain.Enums;

namespace RangoJa.Domain.Entities;

public partial class RecipeItem : BaseEntity
{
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
}
