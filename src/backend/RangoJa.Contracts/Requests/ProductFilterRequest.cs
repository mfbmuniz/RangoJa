using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Requests;

public sealed class ProductFilterRequest : PaginationRequest
{
    public string? Name
    {
        get; set;
    }

    public long? CategoryId
    {
        get; set;
    }

    public MenuItemType? Type
    {
        get; set;
    }

    public bool? HasRecipe
    {
        get; set;
    }

}
