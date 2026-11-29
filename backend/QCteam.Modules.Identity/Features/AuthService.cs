using Microsoft.EntityFrameworkCore;
using QCteam.Modules.Identity.Domain;
using QCteam.Modules.Identity.Features.Contracts;
using QCteam.Modules.Identity.Security;
using QCteam.SharedKernel;

namespace QCteam.Modules.Identity.Features;

public class AuthService : IAuthService
{
    private readonly IAppDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    public AuthService(IAppDbContext db, IPasswordHasher hasher, ITokenService tokens)
    {
        _dbContext = db;
        _passwordHasher = hasher;
        _tokenService = tokens;
    }

    public async Task<Result<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await _dbContext.Set<User>()
            .FirstOrDefaultAsync(u => u.Email == email && u.IsActive, cancellationToken);

        if (user is null || !_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
            return Error.Unauthorized("invalid_credentials", "Zły e-mail lub hasło.");

        return new LoginResponse(_tokenService.GenerateToken(user));
    }
}