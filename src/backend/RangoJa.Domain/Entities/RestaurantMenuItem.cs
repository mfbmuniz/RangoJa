using RangoJa.Domain.Entities.Base;
using RangoJa.Domain.Enums;

namespace RangoJa.Domain.Entities;

public partial class RestaurantMenuItem : BaseEntity
{
    public long RestaurantMenuId
    {
        get; set;
    }
    public long CategoryId
    {
        get; set;
    }
    public long? InventoryId
    {
        get; set;
    }
    public string Name { get; set; } = string.Empty;
    public decimal Price
    {
        get; set;
    }
    public int PreparationTimeMinutes
    {
        get; set;
    }
    public bool IsAvailable
    {
        get; set;
    }
    public string? NutritionalInformation
    {
        get; set;
    }
    public bool ShowOnMenuInitialPage
    {
        get; set;
    }
    public bool ActiveItem
    {
        get; set;
    }
    public MenuItemType Type
    {
        get; set;
    }
    public ICollection<CustomizationTypeItem> CustomizationTypeItems { get; set; } = new List<CustomizationTypeItem>();
    public string? Ingredients
    {
        get; set;
    }
}
