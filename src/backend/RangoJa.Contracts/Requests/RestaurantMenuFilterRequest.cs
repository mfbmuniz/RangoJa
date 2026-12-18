using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Requests;

public sealed class RestaurantMenuFilterRequest : PaginationRequest
{
    public string? Name
    {
        get; set;
    }

    public MenuStatus? MenuStatus
    {
        get; set;
    }

}
