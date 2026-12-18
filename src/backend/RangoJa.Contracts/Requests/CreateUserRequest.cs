using System.ComponentModel.DataAnnotations;

namespace RangoJa.Contracts.Requests;

public sealed class CreateUserRequest
{
    public List<CreateAddressRequest>? Addresses
    {
        get; set;
    }
    public List<CreatePhoneRequest>? Phones
    {
        get; set;
    }
    public List<string>? Roles
    {
        get; set;
    }

    [Required, StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(320)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(1024)]
    public string Password { get; set; } = string.Empty;

    [StringLength(4000)]
    public string? Description
    {
        get; set;
    }
}
