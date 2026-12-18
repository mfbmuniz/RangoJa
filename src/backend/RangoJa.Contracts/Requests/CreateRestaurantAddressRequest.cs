using System.ComponentModel.DataAnnotations;

namespace RangoJa.Contracts.Requests;

public sealed class CreateRestaurantAddressRequest
{
    [Range(1, long.MaxValue)]
    public long RestaurantId
    {
        get; set;
    }

    [Range(1, long.MaxValue)]
    public long AddressId
    {
        get; set;
    }

    [StringLength(4000)]
    public string? Description
    {
        get; set;
    }
}
