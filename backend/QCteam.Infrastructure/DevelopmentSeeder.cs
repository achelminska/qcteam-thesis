using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using QCteam.Modules.Identity.Domain;
using QCteam.SharedKernel;

namespace QCteam.Infrastructure;

public static class DevelopmentSeeder
{
    public static async Task SeedAsync(IServiceProvider services, string? adminPassword)
    {
        if (string.IsNullOrWhiteSpace(adminPassword)) return;

        using var scope = services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

        await EnsureUserAsync(users, "admin@qcteam.local", "Admin", "QCteam", UserRole.Head, adminPassword);
        await EnsureUserAsync(users, "controller@qcteam.local", "Controller", "QCteam", UserRole.Controller, adminPassword);
    }

    // Konto testowe do Swaggera: Head może zapisywać w katalogu, Controller tylko czytać (403 przy zapisie).
    // Konta zakłada UserManager, więc hasło przechodzi przez tę samą walidację i hashowanie co w prawdziwej aplikacji.
    private static async Task EnsureUserAsync(UserManager<User> users, string email,
        string firstName, string lastName, UserRole role, string password)
    {
        if (await users.FindByEmailAsync(email) is not null) return;

        var result = await users.CreateAsync(new User
        {
            UserName = email,
            Email = email,
            FirstName = firstName,
            LastName = lastName,
            Role = role
        }, password);

        if (!result.Succeeded)
            throw new InvalidOperationException(
                $"Seed konta {email} nie powiódł się: {string.Join("; ", result.Errors.Select(e => e.Description))}");
    }
}
