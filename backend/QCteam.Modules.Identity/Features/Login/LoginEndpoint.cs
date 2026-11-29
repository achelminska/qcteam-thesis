using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QCteam.Modules.Identity.Features.Contracts;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Identity.Features.Login;

[Route("api/auth/login")]
[AllowAnonymous]
public class LoginEndpoint : ApiControllerBase
{
    private readonly LoginHandler _handler;

    public LoginEndpoint(LoginHandler handler) => _handler = handler;

    [HttpPost]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(request, ct));
}