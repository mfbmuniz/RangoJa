using RangoJa.Domain.Entities.Base;
using RangoJa.Domain.Enums;

namespace RangoJa.Domain.Entities;

public partial class UserPhone : BaseEntity
{
    public long UserId
    {
        get; set;
    }
    public long PhoneId
    {
        get; set;
    }
}
