using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Responses;

public sealed class RestaurantOwnerDetailsResponse
{
    public RestaurantOwnerResponse Link { get; set; } = null!;

    public UserSummaryResponse User { get; set; } = null!;

}
