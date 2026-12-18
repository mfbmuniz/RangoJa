using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Requests;

public sealed class UpdateRestaurantEmployeeRequest
{
    [Required, StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(320)]
    public string Email { get; set; } = string.Empty;

    [StringLength(4000)]
    public string? Description
    {
        get; set;
    }

    public List<CreateAddressRequest>? Addresses
    {
        get; set;
    }

    public List<CreatePhoneRequest>? Phones
    {
        get; set;
    }

}
