namespace QCteam.Modules.Identity.Features.Contracts;

public record LoginRequest(string Email, string Password);

public record LoginResponse(string Token);