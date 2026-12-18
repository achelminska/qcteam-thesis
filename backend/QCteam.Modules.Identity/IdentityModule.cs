using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using QCteam.Modules.Identity.Features;
using QCteam.Modules.Identity.Features.Login;
using QCteam.Modules.Identity.Security;

namespace QCteam.Modules.Identity;

// Rejestracja wszystkiego, co należy do modułu Identity. Program.cs woła tylko AddIdentityModule(...).
// UserManager i hashowanie haseł dostarcza ASP.NET Core Identity (rejestracja w Infrastructure, bo wymaga AppDbContext).
// Generator tokenów JWT (ITokenService) też leży w Infrastructure.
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
