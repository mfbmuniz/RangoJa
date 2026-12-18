using RangoJa.Domain.Entities.Base;
using RangoJa.Domain.Enums;

namespace RangoJa.Domain.Entities;

public partial class Phone : BaseEntity
{
    public string Number { get; set; } = string.Empty;
    public PhoneType Type
    {
        get; set;
    }
}
