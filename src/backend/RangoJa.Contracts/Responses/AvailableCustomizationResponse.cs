using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Responses;

public sealed class AvailableCustomizationResponse
{
    public long RestaurantMenuItemId
    {
        get; set;
    }

    public string Name { get; set; } = string.Empty;

    public string? Description
    {
        get; set;
    }

    public decimal Price
    {
        get; set;
    }

}
