using Microsoft.EntityFrameworkCore;
using QCteam.Modules.Forms.Domain;
using QCteam.Modules.Forms.Features.Common;
using QCteam.SharedKernel;
using CatalogCategory = QCteam.Modules.Catalog.Domain.Category;

namespace QCteam.Modules.Forms.Features.EffectiveForms;

public class EffectiveFormService : IEffectiveFormService
{
    private readonly IAppDbContext _db;

    public EffectiveFormService(IAppDbContext db) => _db = db;

    public async Task<Result<EffectiveFormResponse>> GetAsync(
        Guid inspectionTypeId, Guid? categoryId, Guid? productId, CancellationToken ct)
    {
        if (!await _db.Set<InspectionType>().AnyAsync(t => t.Id == inspectionTypeId, ct))
            return Error.NotFound("inspection_type_not_found", "Inspection type not found.");

        // kategoria, z której wynikają warstwy: podana albo kategoria produktu
        if (productId is not null)
        {
            categoryId = await _db.ProductCategoryIdAsync(productId.Value);

            if (categoryId is null)
                return Error.NotFound("product_not_found", "Product not found.");
        }
        else if (categoryId is not null && !await _db.Set<CatalogCategory>().AnyAsync(c => c.Id == categoryId, ct))
        {
            return Error.NotFound("category_not_found", "Category not found.");
        }

        var chain = await _db.CategoryChainAsync(categoryId);

        // warstwa produktu tylko dla produktu; w warstwie kategorii bierzemy kategorię nadrzędną i własną
        var templates = await _db.Set<FormTemplate>().AsNoTracking()
            .Where(t => t.InspectionTypeId == inspectionTypeId && t.IsActive
                        && (t.Scope == FormTemplateScope.Global
                            || (t.Scope == FormTemplateScope.Category && chain.Contains(t.CategoryId!.Value))
                            || (t.Scope == FormTemplateScope.Product && t.ProductId == productId)))
            .ToListAsync(ct);

        // od góry: globalna, kategoria nadrzędna, kategoria, produkt
        var ordered = templates
            .OrderBy(t => t.Scope == FormTemplateScope.Category ? 1 + chain.IndexOf(t.CategoryId!.Value) : (int)t.Scope * 10)
            .ToList();

        if (ordered.Count == 0)
            return Error.NotFound("form_not_found", "No form is defined for this inspection type.");

        var templateIds = ordered.Select(t => t.Id).ToList();

        var modules = await _db.Set<FormModule>().AsNoTracking().Where(m => templateIds.Contains(m.TemplateId)).ToListAsync(ct);
        var moduleIds = modules.Select(m => m.Id).ToList();
        var fields = await _db.Set<FormField>().AsNoTracking().Where(f => moduleIds.Contains(f.ModuleId)).ToListAsync(ct);
        var defects = await _db.Set<FormModuleDefect>().AsNoTracking().Where(g => moduleIds.Contains(g.ModuleId)).ToListAsync(ct);

        var layers = ordered
            .Select(t =>
            {
                var layerModules = modules.Where(m => m.TemplateId == t.Id).ToList();
                var ids = layerModules.Select(m => m.Id).ToHashSet();

                return new FormLayer(
                    t, layerModules,
                    fields.Where(f => ids.Contains(f.ModuleId)).ToList(),
                    defects.Where(g => ids.Contains(g.ModuleId)).ToList());
            })
            .ToList();

        var form = EffectiveFormBuilder.Build(inspectionTypeId, layers);

        // dla produktu pola pomiarowe dostają konkretną normę (min, max) z jego norm i norm kategorii
        return productId is null ? form : await SpecificationResolver.ApplyAsync(_db, form, productId.Value, chain, ct);
    }
}
