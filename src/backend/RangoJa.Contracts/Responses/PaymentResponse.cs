using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Responses;

public sealed class PaymentResponse
{
    public long Id
    {
        get; set;
    }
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
    public string? Description
    {
        get; set;
    }
    public DateTime CreatedAt
    {
        get; set;
    }
    public DateTime? ModifiedAt
    {
        get; set;
    }
    public DateTime? DeletedAt
    {
        get; set;
    }
}
