using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Requests;

public sealed class UserFilterRequest : PaginationRequest
{
    public string? Name
    {
        get; set;
    }

}
