using QCteam.Modules.Identity.Features.Contracts;
using QCteam.SharedKernel;

namespace QCteam.Modules.Identity.Features;

public interface IAuthService
{
    Task<Result<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
}