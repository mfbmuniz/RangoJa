using RangoJa.Domain.Entities.Base;
using RangoJa.Domain.Enums;

namespace RangoJa.Domain.Entities;

public partial class PaymentProvider : BaseEntity
{
    public string Name { get; set; } = string.Empty;
}
