using RangoJa.Domain.Entities.Base;
using RangoJa.Domain.Enums;

namespace RangoJa.Domain.Entities;

public partial class Payment : BaseEntity
{
    public long OrderId
    {
        get; set;
    }
    public long PaymentProviderId
    {
        get; set;
    }
    public long? AntiFraudAnalysisId
    {
        get; set;
    }
    public long? PaymentReceiptId
    {
        get; set;
    }
    public decimal Value
    {
        get; set;
    }
    public DateTime? PaymentDate
    {
        get; set;
    }
    public PaymentStatus Status
    {
        get; set;
    }
    public string? Observations
    {
        get; set;
    }
}
