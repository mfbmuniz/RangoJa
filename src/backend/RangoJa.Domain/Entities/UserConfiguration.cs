using RangoJa.Domain.Entities.Base;
using RangoJa.Domain.Enums;

namespace RangoJa.Domain.Entities;

public partial class UserConfiguration : BaseEntity
{
    public long UserId
    {
        get; set;
    }
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}
