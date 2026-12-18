using RangoJa.Domain.Entities.Base;
using RangoJa.Domain.Enums;

namespace RangoJa.Domain.Entities;

public partial class PermissionRole : BaseEntity
{
    public long RoleId
    {
        get; set;
    }
    public long PermissionId
    {
        get; set;
    }
}
