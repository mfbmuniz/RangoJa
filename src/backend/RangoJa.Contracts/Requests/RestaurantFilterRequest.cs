using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Requests;

public sealed class RestaurantFilterRequest : PaginationRequest
{
    public string? Name
    {
        get; set;
    }

    public RestaurantStatus? RestaurantStatus
    {
        get; set;
    }

}
