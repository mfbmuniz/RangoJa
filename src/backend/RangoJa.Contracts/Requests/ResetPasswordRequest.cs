using System.ComponentModel.DataAnnotations;

namespace RangoJa.Contracts.Requests;

public sealed class ResetPasswordRequest
{
    [Required, EmailAddress, StringLength(320)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Token { get; set; } = string.Empty;

    [Required, StringLength(1024)]
    public string NewPassword { get; set; } = string.Empty;
}
