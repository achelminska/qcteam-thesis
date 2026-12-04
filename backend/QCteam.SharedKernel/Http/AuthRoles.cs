namespace QCteam.SharedKernel.Http;

// Nazwy ról do atrybutu [Authorize(Roles = ...)]. Wartości muszą być równe nazwom z enuma UserRole,
// bo token JWT niesie rolę jako tekst (JwtTokenService: new Claim("role", user.Role.ToString())).
public static class AuthRoles
{
    public const string Head = nameof(UserRole.Head);
    public const string Controller = nameof(UserRole.Controller);
}
