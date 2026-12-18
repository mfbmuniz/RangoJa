using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Responses;

public sealed class RecipeResponse
{
    public long MenuItemId
    {
        get; set;
    }

    public IReadOnlyList<RecipeItemResponse> Ingredients { get; set; } = [];

}
