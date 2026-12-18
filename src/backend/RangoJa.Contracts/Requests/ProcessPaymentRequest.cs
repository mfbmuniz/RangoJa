using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Requests;

public sealed class ProcessPaymentRequest
{
    [Range(1, long.MaxValue)]
    public long PaymentProviderId
    {
        get; set;
    }

}
