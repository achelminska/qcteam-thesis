using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using QCteam.Modules.Identity.Features;
using QCteam.Modules.Identity.Features.Login;
using QCteam.Modules.Identity.Security;

namespace QCteam.Modules.Identity;

// Rejestracja wszystkiego, co należy do modułu Identity. Program.cs woła tylko AddIdentityModule(...).
// Implementacje hashera i generatora tokenów (IPasswordHasher, ITokenService) leżą w Infrastructure.
public static class IdentityModule
{
    public static IServiceCollection AddIdentityModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection("Jwt"));

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<LoginHandler>();

        return services;
    }
}
