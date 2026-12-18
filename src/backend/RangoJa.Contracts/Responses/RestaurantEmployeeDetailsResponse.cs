using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Responses;

public sealed class RestaurantEmployeeDetailsResponse
{
    public RestaurantEmployeeResponse Link { get; set; } = null!;

    public UserSummaryResponse User { get; set; } = null!;

}
