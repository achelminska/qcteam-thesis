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
        var categoryId = context.ProductId is not null
            ? await db.ProductCategoryIdAsync(context.ProductId.Value)
            : context.CategoryId;

        return (await db.CategoryChainAsync(categoryId)).ToHashSet();
    }

    // Kategoria produktu; null, gdy produktu nie ma.
    public static async Task<Guid?> ProductCategoryIdAsync(this IAppDbContext db, Guid productId) =>
        await db.Set<CatalogProduct>()
            .Where(p => p.Id == productId)
            .Select(p => (Guid?)p.CategoryId)
            .FirstOrDefaultAsync();

    // Kategoria i jej kategoria nadrzędna, od góry: [nadrzędna, kategoria] albo samo [kategoria]. Puste, gdy kategorii nie podano.
    public static async Task<List<Guid>> CategoryChainAsync(this IAppDbContext db, Guid? categoryId)
    {
        var chain = new List<Guid>();

        if (categoryId is null)
            return chain;

        var parentId = await db.Set<CatalogCategory>()
            .Where(c => c.Id == categoryId)
            .Select(c => c.ParentId)
            .FirstOrDefaultAsync();

        if (parentId is not null)
            chain.Add(parentId.Value);

        chain.Add(categoryId.Value);

        return chain;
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
