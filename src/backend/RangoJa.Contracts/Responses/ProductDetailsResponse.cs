using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Responses;

public sealed class ProductDetailsResponse
{
    public RestaurantMenuItemResponse Product { get; set; } = null!;

    public RecipeResponse? Recipe
    {
        get; set;
    }

    public IReadOnlyList<CustomizationTypeResponse> CustomizationTypes { get; set; } = [];

}
