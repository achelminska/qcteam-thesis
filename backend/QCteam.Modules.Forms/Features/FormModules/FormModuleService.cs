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
        var template = await _db.Set<FormTemplate>().FirstOrDefaultAsync(t => t.Id == templateId);

        if (template is null)
            return Error.NotFound("form_template_not_found", "Form template not found.");

        var module = new FormModule
        {
            TemplateId = templateId,
            Name = request.Name.Trim(),
            SortOrder = request.SortOrder
        };

        if (request.ExtendsModuleId is not null)
        {
            var extended = await FindExtendedModuleAsync(template, request.ExtendsModuleId.Value);

            if (extended.Error is not null)
                return extended.Error!;

            module.ExtendsModuleId = extended.Module!.Id;
            module.Name = extended.Module.Name;
            module.SortOrder = extended.Module.SortOrder;
        }

        _db.Set<FormModule>().Add(module);
        await _db.SaveChangesAsync();

        return ToResponse(module);
    }

    public async Task<Result<FormModuleResponse>> UpdateAsync(Guid id, FormModuleRequest request)
    {
        var module = await _db.Set<FormModule>().FirstOrDefaultAsync(m => m.Id == id);

        if (module is null)
            return Error.NotFound("form_module_not_found", "Form module not found.");

        if (module.ExtendsModuleId is not null)
            return Error.Validation("module_extension_fixed", "A module that extends another module cannot be renamed or reordered.");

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

        // razem z modułem znikają moduły warstw niżej, które go rozszerzały
        var modules = await _db.Set<FormModule>().Where(m => m.Id == id || m.ExtendsModuleId == id).ToListAsync();
        var moduleIds = modules.Select(m => m.Id).ToList();

        var fields = await _db.Set<FormField>().Where(f => moduleIds.Contains(f.ModuleId)).ToListAsync();
        var defectGroups = await _db.Set<FormModuleDefect>().Where(g => moduleIds.Contains(g.ModuleId)).ToListAsync();

        foreach (var field in fields)
            field.SoftDelete(now);

        foreach (var group in defectGroups)
            group.SoftDelete(now);

        foreach (var deleted in modules)
            deleted.SoftDelete(now);

        // warstwy niżej mogły ukryć albo przestawić moduł, jego pola lub grupy usterek
        var elementIds = fields.Select(f => f.Id).Concat(defectGroups.Select(g => g.Id)).Concat(moduleIds).ToList();
        await _db.RemoveFromOverridesAsync(elementIds);

        await _db.SaveChangesAsync();

        return Result.Success();
    }

    // Moduł, który nowy moduł ma rozszerzyć: musi być aktywnym zwykłym modułem jednej z warstw wyżej, a szablon
    // nie może go już rozszerzać. Warstwa globalna nie ma nic nad sobą.
    private async Task<(FormModule? Module, Error? Error)> FindExtendedModuleAsync(FormTemplate template, Guid extendsModuleId)
    {
        if (template.Scope == FormTemplateScope.Global)
            return (null, Error.Validation("extends_global", "The global form has no layers above it to extend."));

        var context = new ModuleContext(template.Id, template.Scope, template.CategoryId, template.ProductId);
        var ancestorIds = await _db.AncestorTemplateIdsAsync(context, template.InspectionTypeId);

        var extended = await _db.Set<FormModule>().FirstOrDefaultAsync(m =>
            m.Id == extendsModuleId && m.IsActive && m.ExtendsModuleId == null && ancestorIds.Contains(m.TemplateId));

        if (extended is null)
            return (null, Error.Validation("extends_module_invalid", "The module to extend must be an active module of a layer above this form."));

        if (await _db.Set<FormModule>().AnyAsync(m => m.TemplateId == template.Id && m.ExtendsModuleId == extendsModuleId))
            return (null, Error.Conflict("module_already_extended", "This form already extends that module."));

        return (extended, null);
    }

    private static FormModuleResponse ToResponse(FormModule m) => new(
        m.Id, m.TemplateId, m.Name, m.SortOrder, m.IsActive, m.CreatedAt, m.UpdatedAt, m.ExtendsModuleId);
}
