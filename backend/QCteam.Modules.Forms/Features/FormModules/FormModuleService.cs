using Microsoft.EntityFrameworkCore;
using QCteam.Modules.Forms.Domain;
using QCteam.Modules.Forms.Features.Common;
using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.FormModules;

public class FormModuleService : IFormModuleService
{
    private readonly IAppDbContext _db;

    public FormModuleService(IAppDbContext db) => _db = db;

    public async Task<Result<FormModuleResponse>> CreateAsync(Guid templateId, FormModuleRequest request)
    {
        if (!await _db.Set<FormTemplate>().AnyAsync(t => t.Id == templateId))
            return Error.NotFound("form_template_not_found", "Form template not found.");

        var module = new FormModule
        {
            TemplateId = templateId,
            Name = request.Name.Trim(),
            SortOrder = request.SortOrder
        };

        _db.Set<FormModule>().Add(module);
        await _db.SaveChangesAsync();

        return ToResponse(module);
    }

    public async Task<Result<FormModuleResponse>> UpdateAsync(Guid id, FormModuleRequest request)
    {
        var module = await _db.Set<FormModule>().FirstOrDefaultAsync(m => m.Id == id);

        if (module is null)
            return Error.NotFound("form_module_not_found", "Form module not found.");

        module.Name = request.Name.Trim();
        module.SortOrder = request.SortOrder;

        await _db.SaveChangesAsync();

        return ToResponse(module);
    }

    // Usuwanie jest miękkie (DeletedAt). Razem z modułem znikają jego pola i grupy usterek, żeby nie wisiały bez sekcji.
    public async Task<Result> DeleteAsync(Guid id)
    {
        var module = await _db.Set<FormModule>().FirstOrDefaultAsync(m => m.Id == id);

        if (module is null)
            return Error.NotFound("form_module_not_found", "Form module not found.");

        var now = DateTime.UtcNow;
        var fields = await _db.Set<FormField>().Where(f => f.ModuleId == id).ToListAsync();
        var defectGroups = await _db.Set<FormModuleDefect>().Where(g => g.ModuleId == id).ToListAsync();

        foreach (var field in fields)
            field.SoftDelete(now);

        foreach (var group in defectGroups)
            group.SoftDelete(now);

        module.SoftDelete(now);

        // warstwy niżej mogły ukryć albo przestawić moduł, jego pola lub grupy usterek
        var elementIds = fields.Select(f => f.Id).Concat(defectGroups.Select(g => g.Id)).Append(id).ToList();
        await _db.RemoveFromOverridesAsync(elementIds);

        await _db.SaveChangesAsync();

        return Result.Success();
    }

    private static FormModuleResponse ToResponse(FormModule m) => new(
        m.Id, m.TemplateId, m.Name, m.SortOrder, m.IsActive, m.CreatedAt, m.UpdatedAt);
}
