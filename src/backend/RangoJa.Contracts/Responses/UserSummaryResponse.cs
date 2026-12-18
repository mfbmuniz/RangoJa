using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Responses;

public sealed class UserSummaryResponse
{
    public long Id
    {
        get; set;
    }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

}
