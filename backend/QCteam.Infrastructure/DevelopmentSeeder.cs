using Microsoft.EntityFrameworkCore;
using QCteam.Modules.Identity.Domain;
using QCteam.Modules.Identity.Security;
using QCteam.SharedKernel;
using Microsoft.Extensions.DependencyInjection;

namespace QCteam.Infrastructure;

public static class DevelopmentSeeder
{
    public static async Task SeedAsync(IServiceProvider services, string? adminPassword)
    {
        if (string.IsNullOrWhiteSpace(adminPassword)) return;

        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

        await EnsureUserAsync(db, hasher, "admin@qcteam.local", "Admin", "QCteam", UserRole.Head, adminPassword);
        await EnsureUserAsync(db, hasher, "controller@qcteam.local", "Controller", "QCteam", UserRole.Controller, adminPassword);
    }

    // Konto testowe do Swaggera: Head może zapisywać w katalogu, Controller tylko czytać (403 przy zapisie).
    private static async Task EnsureUserAsync(AppDbContext db, IPasswordHasher hasher, string email,
        string firstName, string lastName, UserRole role, string password)
    {
        if (await db.Users.AnyAsync(u => u.Email == email)) return;

        db.Users.Add(new User
        {
            Email = email,
            FirstName = firstName,
            LastName = lastName,
            Role = role,
            PasswordHash = hasher.HashPassword(password)
        });
        await db.SaveChangesAsync();
    }
}