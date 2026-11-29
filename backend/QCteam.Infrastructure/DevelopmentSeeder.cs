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

        const string email = "admin@qcteam.local";
        if (await db.Users.AnyAsync(u => u.Email == email)) return;

        db.Users.Add(new User
        {
            Email = email,
            FirstName = "Admin",
            LastName = "QCteam",
            Role = UserRole.Head,
            PasswordHash = hasher.HashPassword(adminPassword)
        });
        await db.SaveChangesAsync();
    }
}