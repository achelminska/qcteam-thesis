using Microsoft.EntityFrameworkCore;
using QCteam.Modules.Forms.Domain;
using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.Common;

internal static class FormOverridesCleanup
{
    // Identyfikatory w jsonb nie mają kluczy obcych, więc po usunięciu modułu, pola albo grupy usterek
    // czyścimy ich wpisy (ukrycie i zmienione wartości) w warstwach niżej. Zapisuje SaveChanges wołającego,
    // czyli usunięcie elementu i czyszczenie dzieją się w jednej transakcji.
    public static async Task RemoveFromOverridesAsync(this IAppDbContext db, IReadOnlyCollection<Guid> elementIds)
    {
        var layers = await db.Set<FormTemplate>()
            .Where(t => t.Scope != FormTemplateScope.Global)
            .ToListAsync();

        foreach (var layer in layers)
        {
            layer.Overrides.Hidden.RemoveAll(id => elementIds.Contains(id));

            foreach (var id in elementIds)
                layer.Overrides.Fields.Remove(id);
        }
    }
}
