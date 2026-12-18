using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Requests;

public sealed class CreateRestaurantRequest
{
    public List<CreateAddressRequest>? Addresses
    {
        get; set;
    }
    public List<CreatePhoneRequest>? Phones
    {
        get; set;
    }

    [Required, StringLength(200)]
    public string Name { get; set; } = string.Empty;
    public RestaurantStatus RestaurantStatus
    {
        get; set;
    }
    public string? Description
    {
        get; set;
    }
}
