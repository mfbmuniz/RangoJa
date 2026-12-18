using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Requests;

public sealed class CreateRestaurantMenuItemRequest
{
    [Range(1, long.MaxValue)]
    public long CategoryId
    {
        get; set;
    }
    public long? InventoryId
    {
        get; set;
    }

    [Required, StringLength(200)]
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

    [Required, StringLength(4000)]
    public string Description { get; set; } = string.Empty;
}
