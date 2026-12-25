using Microsoft.EntityFrameworkCore;
using QCteam.Modules.Forms.Domain;
using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.Common;

// Szablon, do którego należy moduł, i jego warstwa. Potrzebne wszędzie tam, gdzie
// zapis w module zależy od szablonu (pola, grupy usterek).
internal record ModuleContext(Guid TemplateId, FormTemplateScope Scope, Guid? CategoryId, Guid? ProductId);

internal static class FormModuleLookup
{
    // null, gdy modułu nie ma (albo jest usunięty)
    public static async Task<ModuleContext?> FindContextAsync(this IAppDbContext db, Guid moduleId)
    {
        var templateId = await db.Set<FormModule>()
            .Where(m => m.Id == moduleId)
            .Select(m => (Guid?)m.TemplateId)
            .FirstOrDefaultAsync();

        if (templateId is null)
            return null;

        return await db.Set<FormTemplate>()
            .Where(t => t.Id == templateId)
            .Select(t => new ModuleContext(t.Id, t.Scope, t.CategoryId, t.ProductId))
            .FirstAsync();
    }
}
