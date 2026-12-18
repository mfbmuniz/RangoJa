using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Requests;

public sealed class CreatePhoneRequest
{
    [Required, StringLength(200)]
    public string Number { get; set; } = string.Empty;
    public PhoneType Type
    {
        get; set;
    }
    public string? Description
    {
        get; set;
    }
}
