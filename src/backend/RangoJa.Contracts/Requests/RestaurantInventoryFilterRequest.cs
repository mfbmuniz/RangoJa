using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Requests;

public sealed class RestaurantInventoryFilterRequest : PaginationRequest
{
    public string? Name
    {
        get; set;
    }

    public MeasurementUnit? MeasurementUnit
    {
        get; set;
    }

}
