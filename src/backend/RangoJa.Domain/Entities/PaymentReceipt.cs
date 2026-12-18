using RangoJa.Domain.Entities.Base;
using RangoJa.Domain.Enums;

namespace RangoJa.Domain.Entities;

public partial class PaymentReceipt : BaseEntity
{
    public string ReceiptCode { get; set; } = string.Empty;
    public string? ReceiptURL
    {
        get; set;
    }
    public DateTime IssuedAt
    {
        get; set;
    }
}
