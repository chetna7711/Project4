using System.Security.Claims;
using MemberApi.Exceptions;

namespace MemberApi.Common;

public static class ClaimsPrincipalExtensions
{
    public static int GetMemberId(this ClaimsPrincipal user)
    {
        var sub = user.FindFirstValue("sub");
        if (!int.TryParse(sub, out var memberId))
        {
            throw new UnauthorizedException("Invalid or expired token");
        }

        return memberId;
    }
}
