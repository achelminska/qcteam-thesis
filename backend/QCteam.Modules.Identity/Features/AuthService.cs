using Microsoft.AspNetCore.Identity;
using QCteam.Modules.Identity.Domain;
using QCteam.Modules.Identity.Features.Contracts;
using QCteam.Modules.Identity.Security;
using QCteam.SharedKernel;

namespace QCteam.Modules.Identity.Features;

public class AuthService : IAuthService
{
    private readonly UserManager<User> _userManager;
    private readonly ITokenService _tokenService;

    public AuthService(UserManager<User> userManager, ITokenService tokens)
    {
        _userManager = userManager;
        _tokenService = tokens;
    }

    // Logowanie zapisuje licznik błędnych prób, więc (zgodnie z uwagą promotora) nie przyjmuje CancellationToken.
    public async Task<Result<LoginResponse>> LoginAsync(LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email.Trim());

        // jeden komunikat dla każdego błędu: nie ujawniamy, czy konto istnieje, jest nieaktywne albo zablokowane
        if (user is null || !user.IsActive || await _userManager.IsLockedOutAsync(user))
            return InvalidCredentials();

        if (!await _userManager.CheckPasswordAsync(user, request.Password))
        {
            // po kilku błędnych próbach z rzędu Identity blokuje konto na kilkanaście minut
            await _userManager.AccessFailedAsync(user);
            return InvalidCredentials();
        }

        await _userManager.ResetAccessFailedCountAsync(user);

        return new LoginResponse(_tokenService.GenerateToken(user));
    }

    private static Error InvalidCredentials()
        => Error.Unauthorized("invalid_credentials", "Wrong email or password.");
}
