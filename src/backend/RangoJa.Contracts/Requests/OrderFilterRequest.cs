using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Requests;

public sealed class OrderFilterRequest : PaginationRequest
{
    public DateTime? StartDate
    {
        get; set;
    }

    public DateTime? EndDate
    {
        get; set;
    }

    public long? OrderStatusId
    {
        get; set;
    }

    public string? OrderUniqueIdentifier
    {
        get; set;
    }

    public long? SalesChannelId
    {
        get; set;
    }

}
