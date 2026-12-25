using System.Security.Claims;

namespace QCteam.SharedKernel.Http;

// Kto wykonuje żądanie. Token JWT niesie id w "sub" i rolę w "role" (JwtTokenService), a MapInboundClaims jest wyłączone.
public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal user) =>
        Guid.TryParse(user.FindFirst("sub")?.Value, out var id) ? id : Guid.Empty;

    public static bool IsHead(this ClaimsPrincipal user) => user.IsInRole(AuthRoles.Head);
}
