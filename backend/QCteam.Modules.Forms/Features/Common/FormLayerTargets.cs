using Microsoft.EntityFrameworkCore;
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
}
