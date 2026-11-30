using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QCteam.Infrastructure.Security;
using QCteam.Modules.Identity.Security;
using QCteam.SharedKernel;

namespace QCteam.Infrastructure;

// Rejestracja warstwy infrastruktury: baza danych oraz implementacje, których moduły potrzebują, ale same ich nie znają.
public static class InfrastructureModule
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());

        services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
        services.AddSingleton<ITokenService, JwtTokenService>();

        return services;
    }
}
