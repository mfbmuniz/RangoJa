using System.Security.Claims;

namespace RangoJa.API.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static long GetRequiredUserId(this ClaimsPrincipal principal)
    {
        return long.Parse(principal.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }
}
