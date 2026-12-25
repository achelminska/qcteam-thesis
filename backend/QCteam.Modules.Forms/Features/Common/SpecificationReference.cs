using Microsoft.EntityFrameworkCore;
using QCteam.Modules.Forms.Domain;
using QCteam.SharedKernel;
using CatalogSpecification = QCteam.Modules.Catalog.Domain.Specification;

namespace QCteam.Modules.Forms.Features.Common;

internal static class SpecificationReference
{
    // Sprawdza normę wskazaną w formularzu: po id (musi pasować do warstwy) albo po nazwie (musi istnieć norma o tej nazwie).
    // Szablon globalny nie zna produktu, więc może wskazać normę tylko po nazwie.
    // Zwraca Error albo null, gdy wszystko jest w porządku.
    public static async Task<Error?> CheckAsync(IAppDbContext db, Guid? specificationId, string? specName, ModuleContext context)
    {
        if (specificationId is not null)
        {
            if (context.Scope == FormTemplateScope.Global)
                return Error.Validation("specification_id_global", "A global template cannot point to one specification; use the specification name.");

            var specification = await db.Set<CatalogSpecification>()
                .Where(s => s.Id == specificationId)
                .Select(s => new { s.CategoryId, s.ProductId })
                .FirstOrDefaultAsync();

            if (specification is null)
                return Error.Validation("specification_not_found", "The selected specification does not exist.");

            // norma produktu pasuje do warstwy tego produktu, norma kategorii do warstwy tej kategorii (lub podkategorii)
            var categoryIds = await db.AllowedCategoryIdsAsync(context);

            var fits = specification.ProductId is not null
                ? specification.ProductId == context.ProductId
                : categoryIds.Contains(specification.CategoryId!.Value);

            if (!fits)
                return Error.Validation("specification_scoped", "This specification belongs to another category or product than this form layer.");
        }

        if (!string.IsNullOrWhiteSpace(specName))
        {
            var name = specName.Trim().ToLower();

            if (!await db.Set<CatalogSpecification>().AnyAsync(s => s.Name.ToLower() == name))
                return Error.Validation("specification_not_found", "No specification with this name exists.");
        }

        return null;
    }
}
