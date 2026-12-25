using System.Reflection;
using Microsoft.AspNetCore.Mvc.Routing;
using QCteam.Modules.Catalog;
using QCteam.Modules.Forms;
using QCteam.Modules.Inspections;
using QCteam.SharedKernel.Http;

namespace Tests.Unit;

// Pilnuje zasady: akcje zmieniające dane nie przyjmują CancellationToken.
// Gdy klient zerwie połączenie w trakcie zapisu, operacja ma się dokończyć, a nie zostać przerwana w pół kroku
// (np. rekord zdjęcia zapisany, a plik jeszcze nie). Odczyty nadal mogą być anulowane.
public class CatalogWriteActionsTests
{
    private static IEnumerable<(string Name, MethodInfo Method)> WriteActions() =>
        new[] { typeof(CatalogModule).Assembly, typeof(FormsModule).Assembly, typeof(InspectionsModule).Assembly }
            .SelectMany(a => a.GetTypes())
            .Where(t => t.IsSubclassOf(typeof(ApiControllerBase)) && !t.IsAbstract)
            .SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(m => m.GetCustomAttributes<HttpMethodAttribute>().Any())
                .Where(m => m.GetCustomAttributes<HttpMethodAttribute>().Any(a => a.HttpMethods.Any(h => h != "GET")))
                .Select(m => ($"{t.Name}.{m.Name}", m)));

    [Fact]
    public void WriteActions_AreFound()
    {
        Assert.NotEmpty(WriteActions());
    }

    [Fact]
    public void WriteActions_DoNotTakeCancellationToken()
    {
        var offenders = WriteActions()
            .Where(a => a.Method.GetParameters().Any(p => p.ParameterType == typeof(CancellationToken)))
            .Select(a => a.Name)
            .ToList();

        Assert.True(offenders.Count == 0, "Write actions must not accept CancellationToken: " + string.Join(", ", offenders));
    }
}
