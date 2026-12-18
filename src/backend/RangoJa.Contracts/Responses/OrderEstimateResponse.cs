using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Responses;

public sealed class OrderEstimateResponse
{
    public decimal Subtotal
    {
        get; set;
    }

    public decimal ServiceTax
    {
        get; set;
    }

    public decimal ServiceAttendanceFee
    {
        get; set;
    }

    public decimal FreightValue
    {
        get; set;
    }

    public decimal DiscountValue
    {
        get; set;
    }

    public decimal TotalPrice
    {
        get; set;
    }

}
