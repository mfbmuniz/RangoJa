using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Responses;

public sealed class OrderAvailableActionsResponse
{
    public long OrderId
    {
        get; set;
    }

    public IReadOnlyList<string> AvailableActions { get; set; } = [];

}
