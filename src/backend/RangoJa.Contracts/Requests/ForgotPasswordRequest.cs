using System.ComponentModel.DataAnnotations;

namespace RangoJa.Contracts.Requests;

public sealed class ForgotPasswordRequest
{
    [Required, EmailAddress, StringLength(320)]
    public string Email { get; set; } = string.Empty;
}
