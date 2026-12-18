using System.ComponentModel.DataAnnotations;

namespace RangoJa.Contracts.Requests;

public sealed class CreateUserPhoneRequest
{
    [Range(1, long.MaxValue)]
    public long UserId
    {
        get; set;
    }

    [Range(1, long.MaxValue)]
    public long PhoneId
    {
        get; set;
    }

    [StringLength(4000)]
    public string? Description
    {
        get; set;
    }
}
