using Microsoft.EntityFrameworkCore;
using QCteam.Modules.Forms.Domain;
using QCteam.SharedKernel;
using CatalogDefectType = QCteam.Modules.Catalog.Domain.DefectType;

namespace QCteam.Modules.Forms.Features.Common;

internal static class DefectTypeReference
{
    // Sprawdza usterkę wskazaną w formularzu: musi istnieć i być aktywna. Usterka ogólna pasuje do każdej warstwy;
    // usterka kategorii albo produktu tylko do warstwy tej kategorii (lub jej podkategorii) albo tego produktu.
    // Zwraca Error albo null, gdy wszystko jest w porządku; null w defectTypeId oznacza "brak usterki".
    public static async Task<Error?> CheckAsync(IAppDbContext db, Guid? defectTypeId, ModuleContext context)
    {
        if (defectTypeId is null)
            return null;

        var defect = await db.Set<CatalogDefectType>()
            .Where(d => d.Id == defectTypeId)
            .Select(d => new { d.IsActive, d.CategoryId, d.ProductId })
            .FirstOrDefaultAsync();

        if (defect is null)
            return Error.Validation("defect_type_not_found", "The selected defect type does not exist.");

        if (!defect.IsActive)
            return Error.Validation("defect_type_inactive", "The selected defect type is inactive.");

        if (defect.CategoryId is null && defect.ProductId is null)
            return null;

        var categoryIds = await db.AllowedCategoryIdsAsync(context);

        var fits = (defect.CategoryId is not null && categoryIds.Contains(defect.CategoryId.Value))
                   || (defect.ProductId is not null && defect.ProductId == context.ProductId);

        if (fits)
            return null;

        return context.Scope == FormTemplateScope.Global
            ? Error.Validation("defect_type_scoped", "A global form can only use general defect types, not ones assigned to a category or product.")
            : Error.Validation("defect_type_scoped", "This defect type belongs to another category or product than this form layer.");
    }
}
