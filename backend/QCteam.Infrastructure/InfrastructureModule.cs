using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QCteam.Infrastructure.Security;
using QCteam.Modules.Identity.Domain;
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

        // ASP.NET Core Identity: hashowanie haseł, walidacja haseł i blokada konta (UserManager). Bez ról z Identity: rola jest kolumną Role w users.
        services.AddIdentityCore<User>(options =>
            {
                options.User.RequireUniqueEmail = true;

                options.Password.RequiredLength = 10;
                options.Password.RequireNonAlphanumeric = false;

                // 5 błędnych haseł z rzędu blokuje konto na 15 minut
                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);

                // schemat bez tabeli kluczy dostępu (passkeys), z której nie korzystamy
                options.Stores.SchemaVersion = IdentitySchemaVersions.Version2;
            })
            .AddEntityFrameworkStores<AppDbContext>();
        services.AddSingleton<ITokenService, JwtTokenService>();

        return services;
    }
}
