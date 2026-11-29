using QCteam.Modules.Identity.Features.Contracts;
using QCteam.SharedKernel;

namespace QCteam.Modules.Identity.Features.Login;

public class LoginHandler
{
    private readonly IAuthService _authService;

    public LoginHandler(IAuthService authService) => _authService = authService;

    public Task<Result<LoginResponse>> HandleAsync(LoginRequest request, CancellationToken ct)
        => _authService.LoginAsync(request, ct);
}