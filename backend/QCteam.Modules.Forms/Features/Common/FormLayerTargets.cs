using Microsoft.EntityFrameworkCore;
using QCteam.Modules.Forms.Domain;
using QCteam.SharedKernel;
using CatalogCategory = QCteam.Modules.Catalog.Domain.Category;
using CatalogProduct = QCteam.Modules.Catalog.Domain.Product;

namespace QCteam.Modules.Forms.Features.Common;

internal static class FormLayerTargets
{
    // Kategorie, których usterek i norm wolno użyć w danej warstwie: kategoria warstwy (dla produktu: kategoria
    // produktu) i jej kategoria nadrzędna. Warstwa globalna nie ma celu, więc zbiór jest pusty.
    public static async Task<HashSet<Guid>> AllowedCategoryIdsAsync(this IAppDbContext db, ModuleContext context)
    {
        var categoryId = context.CategoryId;

        if (context.ProductId is not null)
        {
            categoryId = await db.Set<CatalogProduct>()
                .Where(p => p.Id == context.ProductId)
                .Select(p => (Guid?)p.CategoryId)
                .FirstOrDefaultAsync();
        }

        var ids = new HashSet<Guid>();

        if (categoryId is null)
            return ids;

        ids.Add(categoryId.Value);

        var parentId = await db.Set<CatalogCategory>()
            .Where(c => c.Id == categoryId)
            .Select(c => c.ParentId)
            .FirstOrDefaultAsync();

        if (parentId is not null)
            ids.Add(parentId.Value);

        return ids;
    }

    // Szablony warstw wyżej, z których składa się formularz: globalny, kategorii nadrzędnej i (dla produktu) kategorii
    // produktu, wszystkie tego samego typu inspekcji. Tylko do tych szablonów mogą odnosić się Overrides warstwy.
    public static async Task<List<Guid>> AncestorTemplateIdsAsync(this IAppDbContext db, ModuleContext context, Guid inspectionTypeId)
    {
        var categoryIds = await db.AllowedCategoryIdsAsync(context);

        // dla warstwy kategorii jej własna kategoria nie jest "wyżej", wyżej jest dopiero kategoria nadrzędna
        if (context.Scope == FormTemplateScope.Category && context.CategoryId is not null)
            categoryIds.Remove(context.CategoryId.Value);

        return await db.Set<FormTemplate>()
            .Where(t => t.InspectionTypeId == inspectionTypeId && t.Id != context.TemplateId
                        && (t.Scope == FormTemplateScope.Global
                            || (t.Scope == FormTemplateScope.Category && categoryIds.Contains(t.CategoryId!.Value))))
            .Select(t => t.Id)
            .ToListAsync();
    }
}
