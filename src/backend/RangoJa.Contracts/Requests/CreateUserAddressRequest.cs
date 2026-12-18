using System.ComponentModel.DataAnnotations;

namespace RangoJa.Contracts.Requests;

public sealed class CreateUserAddressRequest
{
    [Range(1, long.MaxValue)]
    public long UserId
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
