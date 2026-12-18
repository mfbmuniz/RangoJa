using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Requests;

public sealed class CreateRecipeRequest
{
    [Required, MinLength(1)]
    public List<RecipeItemRequest> Ingredients { get; set; } = [];

}
