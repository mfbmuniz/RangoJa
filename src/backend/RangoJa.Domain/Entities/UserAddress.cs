using RangoJa.Domain.Entities.Base;
using RangoJa.Domain.Enums;

namespace RangoJa.Domain.Entities;

public partial class UserAddress : BaseEntity
{
    public long UserId
    {
        get; set;
    }
    public long AddressId
    {
        get; set;
    }
}
