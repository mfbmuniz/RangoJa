using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Responses;

public sealed class RestaurantMenuItemResponse
{
    public long Id
    {
        get; set;
    }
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
    public List<long> CustomizationTypeIds { get; set; } = [];
    public string? Ingredients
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
