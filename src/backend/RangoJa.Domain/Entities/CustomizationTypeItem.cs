using RangoJa.Domain.Entities.Base;

namespace RangoJa.Domain.Entities;

public sealed class CustomizationTypeItem : BaseEntity
{
    public long RestaurantMenuItemId
    {
        get; set;
    }
    public long CustomizationTypeId
    {
        get; set;
    }
    public RestaurantMenuItem RestaurantMenuItem { get; set; } = null!;
    public CustomizationType CustomizationType { get; set; } = null!;
}
