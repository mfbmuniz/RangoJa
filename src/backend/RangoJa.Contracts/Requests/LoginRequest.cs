using System.ComponentModel.DataAnnotations;

namespace RangoJa.Contracts.Requests;

public sealed class LoginRequest
{
    [Required, EmailAddress, StringLength(320)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
