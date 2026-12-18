using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Responses;

public sealed class PaymentReceiptResponse
{
    public long Id
    {
        get; set;
    }
    public string ReceiptCode { get; set; } = string.Empty;
    public string? ReceiptURL
    {
        get; set;
    }
    public DateTime IssuedAt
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
