using Microsoft.EntityFrameworkCore;
using QCteam.Modules.Forms.Domain;
using QCteam.Modules.Forms.Features.FormFields;
using QCteam.Modules.Forms.Features.FormModuleDefects;
using QCteam.SharedKernel;
using CatalogCategory = QCteam.Modules.Catalog.Domain.Category;
using CatalogProduct = QCteam.Modules.Catalog.Domain.Product;

namespace QCteam.Modules.Forms.Features.FormTemplates;

public class FormTemplateService : IFormTemplateService
{
    private readonly IAppDbContext _db;

    public FormTemplateService(IAppDbContext db) => _db = db;

    public async Task<Result<FormTemplateSummary>> CreateAsync(FormTemplateRequest request)
    {
        var typeActive = await _db.Set<InspectionType>()
            .Where(t => t.Id == request.InspectionTypeId)
            .Select(t => (bool?)t.IsActive)
            .FirstOrDefaultAsync();

        if (typeActive is null)
            return Error.Validation("inspection_type_not_found", "The selected inspection type does not exist.");

        if (typeActive == false)
            return Error.Validation("inspection_type_inactive", "The selected inspection type is inactive.");

        var targetError = await CheckTargetAsync(request);
        if (targetError is not null)
            return targetError;

        // jeden szablon na typ inspekcji, warstwę i cel (to samo pilnują unikalne indeksy w bazie)
        if (await _db.Set<FormTemplate>().AnyAsync(t =>
                t.InspectionTypeId == request.InspectionTypeId && t.Scope == request.Scope
                && t.CategoryId == request.CategoryId && t.ProductId == request.ProductId))
            return Error.Conflict("form_template_exists", "This inspection type already has a form template for this layer.");

        var template = new FormTemplate
        {
            InspectionTypeId = request.InspectionTypeId,
            Scope = request.Scope,
            CategoryId = request.CategoryId,
            ProductId = request.ProductId
        };

        _db.Set<FormTemplate>().Add(template);
        await _db.SaveChangesAsync();

        return ToSummary(template);
    }

    // Kategoria albo produkt warstwy musi istnieć i być aktywny (kształt żądania sprawdza handler).
    private async Task<Error?> CheckTargetAsync(FormTemplateRequest request)
    {
        if (request.CategoryId is not null)
        {
            var active = await _db.Set<CatalogCategory>()
                .Where(c => c.Id == request.CategoryId)
                .Select(c => (bool?)c.IsActive)
                .FirstOrDefaultAsync();

            if (active is null)
                return Error.Validation("category_not_found", "The selected category does not exist.");

            if (active == false)
                return Error.Validation("category_inactive", "The selected category is inactive.");
        }

        if (request.ProductId is not null)
        {
            var active = await _db.Set<CatalogProduct>()
                .Where(p => p.Id == request.ProductId)
                .Select(p => (bool?)p.IsActive)
                .FirstOrDefaultAsync();

            if (active is null)
                return Error.Validation("product_not_found", "The selected product does not exist.");

            if (active == false)
                return Error.Validation("product_inactive", "The selected product is inactive.");
        }

        return null;
    }

    public async Task<Result<FormTemplateResponse>> GetAsync(Guid id, CancellationToken ct)
    {
        var template = await _db.Set<FormTemplate>().AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, ct);

        if (template is null)
            return Error.NotFound("form_template_not_found", "Form template not found.");

        var modules = await _db.Set<FormModule>().AsNoTracking()
            .Where(m => m.TemplateId == id)
            .OrderBy(m => m.SortOrder).ThenBy(m => m.Name)
            .ToListAsync(ct);

        var moduleIds = modules.Select(m => m.Id).ToList();

        var fields = await _db.Set<FormField>().AsNoTracking()
            .Where(f => moduleIds.Contains(f.ModuleId))
            .OrderBy(f => f.SortOrder).ThenBy(f => f.Label)
            .ToListAsync(ct);

        var defects = await _db.Set<FormModuleDefect>().AsNoTracking()
            .Where(g => moduleIds.Contains(g.ModuleId))
            .OrderBy(g => g.SortOrder)
            .ToListAsync(ct);

        var tree = modules
            .Select(m => new FormTemplateModuleResponse(
                m.Id, m.Name, m.SortOrder,
                fields.Where(f => f.ModuleId == m.Id).Select(FormFieldService.ToResponse).ToList(),
                defects.Where(g => g.ModuleId == m.Id).Select(FormModuleDefectService.ToResponse).ToList(),
                m.ExtendsModuleId))
            .ToList();

        return new FormTemplateResponse(
            template.Id, template.InspectionTypeId, template.Scope, template.CategoryId, template.ProductId,
            template.CopiedFromTemplateId, template.CopiedAt, template.Overrides,
            template.IsActive, template.CreatedAt, template.UpdatedAt, tree);
    }

    public async Task<Result<List<FormTemplateSummary>>> ListAsync(Guid? inspectionTypeId, bool includeInactive, CancellationToken ct)
    {
        var query = _db.Set<FormTemplate>().AsNoTracking();

        if (inspectionTypeId is not null)
            query = query.Where(t => t.InspectionTypeId == inspectionTypeId);

        // domyślnie tylko aktywne; nieaktywne (dezaktywowane) są widoczne na życzenie
        if (!includeInactive)
            query = query.Where(t => t.IsActive);

        var templates = await query
            .OrderBy(t => t.CreatedAt)
            .ToListAsync(ct);

        return templates.Select(ToSummary).ToList();
    }

    // Zastępuje cały Overrides warstwy (Head wysyła stan, jaki chce mieć). Warstwa globalna nie ma nad sobą nic do zmiany.
    public async Task<Result<FormTemplateOverrides>> SetOverridesAsync(Guid id, FormTemplateOverrides overrides)
    {
        var template = await _db.Set<FormTemplate>().FirstOrDefaultAsync(t => t.Id == id);

        if (template is null)
            return Error.NotFound("form_template_not_found", "Form template not found.");

        if (template.Scope == FormTemplateScope.Global)
            return Error.Validation("overrides_global", "The global form has no layer above it, so it has nothing to override.");

        var error = await FormTemplateOverridesCheck.CheckAsync(_db, template, overrides);
        if (error is not null)
            return error;

        overrides.Hidden = overrides.Hidden.Distinct().ToList();
        template.Overrides = overrides;

        await _db.SaveChangesAsync();

        return template.Overrides;
    }

    public async Task<Result> DeactivateAsync(Guid id) => await SetActiveAsync(id, false);

    public async Task<Result> ActivateAsync(Guid id) => await SetActiveAsync(id, true);

    private async Task<Result> SetActiveAsync(Guid id, bool isActive)
    {
        var template = await _db.Set<FormTemplate>().FirstOrDefaultAsync(t => t.Id == id);

        if (template is null)
            return Error.NotFound("form_template_not_found", "Form template not found.");

        template.IsActive = isActive;

        await _db.SaveChangesAsync();

        return Result.Success();
    }

    private static FormTemplateSummary ToSummary(FormTemplate t) => new(
        t.Id, t.InspectionTypeId, t.Scope, t.CategoryId, t.ProductId, t.CopiedFromTemplateId, t.CopiedAt,
        t.IsActive, t.CreatedAt, t.UpdatedAt);
}
