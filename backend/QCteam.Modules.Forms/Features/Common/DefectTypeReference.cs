using Microsoft.EntityFrameworkCore;
using QCteam.Modules.Forms.Domain;
using QCteam.SharedKernel;
using CatalogDefectType = QCteam.Modules.Catalog.Domain.DefectType;

namespace QCteam.Modules.Forms.Features.Common;

internal static class DefectTypeReference
{
    // Sprawdza usterkę wskazaną w formularzu: musi istnieć i być aktywna. Szablon globalny dotyczy
    // wszystkich produktów, więc może używać tylko usterek ogólnych (bez kategorii i produktu).
    // Zwraca Error albo null, gdy wszystko jest w porządku; null w defectTypeId oznacza "brak usterki".
    public static async Task<Error?> CheckAsync(IAppDbContext db, Guid? defectTypeId, FormTemplateScope scope)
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

        if (scope == FormTemplateScope.Global && (defect.CategoryId is not null || defect.ProductId is not null))
            return Error.Validation("defect_type_scoped", "A global form can only use general defect types, not ones assigned to a category or product.");

        return null;
    }
}
