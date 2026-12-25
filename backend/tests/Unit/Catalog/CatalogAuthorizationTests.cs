using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Routing;
using QCteam.Modules.Catalog;
using QCteam.Modules.Forms;
using QCteam.SharedKernel.Http;

namespace Tests.Unit;

// Pilnuje zasady z docs: katalog i formularze zmienia tylko Head, a czytać może każdy zalogowany.
// Test działa na atrybutach, więc nie potrzebuje serwera ani bazy.
public class CatalogAuthorizationTests
{
    private static readonly Assembly[] Modules =
    [
        typeof(CatalogModule).Assembly,
        typeof(FormsModule).Assembly,
    ];

    private static IEnumerable<(string Name, MethodInfo Method)> AllActions() =>
        Modules.SelectMany(a => a.GetTypes())
            .Where(t => t.IsSubclassOf(typeof(ApiControllerBase)) && !t.IsAbstract)
            .SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(m => m.GetCustomAttributes<HttpMethodAttribute>().Any())
                .Select(m => ($"{t.Name}.{m.Name}", m)));

    private static bool IsRead(MethodInfo m) =>
        m.GetCustomAttributes<HttpMethodAttribute>().All(a => a.HttpMethods.All(h => h == "GET"));

    private static AuthorizeAttribute? RoleRule(MethodInfo m) =>
        m.GetCustomAttributes<AuthorizeAttribute>().FirstOrDefault(a => !string.IsNullOrEmpty(a.Roles));

    [Fact]
    public void Actions_AreFound()
    {
        Assert.NotEmpty(AllActions());
    }

    [Fact]
    public void WriteActions_RequireHeadRole()
    {
        var missing = AllActions()
            .Where(a => !IsRead(a.Method))
            .Where(a => RoleRule(a.Method)?.Roles != AuthRoles.Head)
            .Select(a => a.Name)
            .ToList();

        Assert.True(missing.Count == 0, "Brak [Authorize(Roles = Head)]: " + string.Join(", ", missing));
    }

    [Fact]
    public void ReadActions_DoNotRequireHeadRole()
    {
        var tooStrict = AllActions()
            .Where(a => IsRead(a.Method))
            .Where(a => RoleRule(a.Method) is not null)
            .Select(a => a.Name)
            .ToList();

        Assert.True(tooStrict.Count == 0, "Read actions must require login only: " + string.Join(", ", tooStrict));
    }
}
