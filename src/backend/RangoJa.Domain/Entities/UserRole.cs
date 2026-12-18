using RangoJa.Domain.Entities.Base;
using RangoJa.Domain.Enums;

namespace RangoJa.Domain.Entities;

public partial class UserRole : BaseEntity
{
    public long UserId
    {
        get; set;
    }
    public long RoleId
    {
        get; set;
    }
}
