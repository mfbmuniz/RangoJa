using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Requests;

public sealed class RestaurantMenuItemFilterRequest : PaginationRequest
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

    public bool? ActiveItem
    {
        get; set;
    }

    public bool? IsAvailable
    {
        get; set;
    }

}
