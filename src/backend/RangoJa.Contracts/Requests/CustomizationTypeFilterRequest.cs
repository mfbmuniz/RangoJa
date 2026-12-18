using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Requests;

public sealed class CustomizationTypeFilterRequest : PaginationRequest
{
    public string? Code
    {
        get; set;
    }

}
