using Microsoft.EntityFrameworkCore;
using QCteam.Modules.Forms.Domain;
using QCteam.Modules.Forms.Features.FormFields;
using QCteam.Modules.Forms.Features.FormModuleDefects;
using QCteam.SharedKernel;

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

        // jeden szablon globalny na typ inspekcji (to samo pilnuje unikalny indeks w bazie)
        if (await _db.Set<FormTemplate>().AnyAsync(t => t.InspectionTypeId == request.InspectionTypeId && t.Scope == FormTemplateScope.Global))
            return Error.Conflict("form_template_exists", "This inspection type already has a global form template.");

        var template = new FormTemplate
        {
            InspectionTypeId = request.InspectionTypeId,
            Scope = FormTemplateScope.Global
        };

        _db.Set<FormTemplate>().Add(template);
        await _db.SaveChangesAsync();

        return ToSummary(template);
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
                defects.Where(g => g.ModuleId == m.Id).Select(FormModuleDefectService.ToResponse).ToList()))
            .ToList();

        return new FormTemplateResponse(
            template.Id, template.InspectionTypeId, template.Scope, template.CategoryId, template.ProductId,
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
        t.Id, t.InspectionTypeId, t.Scope, t.CategoryId, t.ProductId, t.IsActive, t.CreatedAt, t.UpdatedAt);
}
