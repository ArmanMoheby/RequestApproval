using System.Security.Claims;
using System.Security.Principal;

namespace RequestApproval.Application.Common.Extensions;

public static class IdentityExtensions
{
    public static string? FindFirstValue(this ClaimsIdentity identity, string claimType)
    {
        return identity.FindFirst(claimType)?.Value;
    }

    public static string? FindFirstValue(this IIdentity identity, string claimType)
    {
        var claimsIdentity = identity as ClaimsIdentity;
        return claimsIdentity?.FindFirstValue(claimType);
    }

    public static string? GetUserId(this IIdentity identity)
    {
        return identity?.FindFirstValue(ClaimTypes.NameIdentifier);
    }


    public static string? GetUserName(this IIdentity identity)
    {
        return identity.FindFirstValue(ClaimTypes.Name);
    }
}