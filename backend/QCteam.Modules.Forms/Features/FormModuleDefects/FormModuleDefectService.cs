using Microsoft.EntityFrameworkCore;
using QCteam.Modules.Forms.Domain;
using QCteam.Modules.Forms.Features.Common;
using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.FormModuleDefects;

public class FormModuleDefectService : IFormModuleDefectService
{
    private readonly IAppDbContext _db;

    public FormModuleDefectService(IAppDbContext db) => _db = db;

    public async Task<Result<FormModuleDefectResponse>> CreateAsync(Guid moduleId, FormModuleDefectRequest request)
    {
        var context = await _db.FindContextAsync(moduleId);

        if (context is null)
            return Error.NotFound("form_module_not_found", "Form module not found.");

        var error = await DefectTypeReference.CheckAsync(_db, request.DefectTypeId, context)
                    ?? await CheckUniqueAsync(moduleId, request.DefectTypeId, null);
        if (error is not null)
            return error;

        var group = new FormModuleDefect
        {
            ModuleId = moduleId,
            DefectTypeId = request.DefectTypeId,
            SortOrder = request.SortOrder
        };

        _db.Set<FormModuleDefect>().Add(group);
        await _db.SaveChangesAsync();

        return ToResponse(group);
    }

    public async Task<Result<FormModuleDefectResponse>> UpdateAsync(Guid id, FormModuleDefectRequest request)
    {
        var group = await _db.Set<FormModuleDefect>().FirstOrDefaultAsync(g => g.Id == id);

        if (group is null)
            return Error.NotFound("form_module_defect_not_found", "Defect group not found.");

        var context = await _db.FindContextAsync(group.ModuleId);

        var error = await DefectTypeReference.CheckAsync(_db, request.DefectTypeId, context!)
                    ?? await CheckUniqueAsync(group.ModuleId, request.DefectTypeId, id);
        if (error is not null)
            return error;

        group.DefectTypeId = request.DefectTypeId;
        group.SortOrder = request.SortOrder;

        await _db.SaveChangesAsync();

        return ToResponse(group);
    }

    // Usuwanie jest miękkie (DeletedAt): grupa znika z modułu, ale zostaje w bazie.
    public async Task<Result> DeleteAsync(Guid id)
    {
        var group = await _db.Set<FormModuleDefect>().FirstOrDefaultAsync(g => g.Id == id);

        if (group is null)
            return Error.NotFound("form_module_defect_not_found", "Defect group not found.");

        group.SoftDelete(DateTime.UtcNow);
        await _db.RemoveFromOverridesAsync(new[] { id });

        await _db.SaveChangesAsync();

        return Result.Success();
    }

    // Ta sama usterka może być w module tylko raz (to samo pilnuje unikalny indeks w bazie).
    private async Task<Error?> CheckUniqueAsync(Guid moduleId, Guid defectTypeId, Guid? selfId)
    {
        var exists = await _db.Set<FormModuleDefect>()
            .AnyAsync(g => g.ModuleId == moduleId && g.DefectTypeId == defectTypeId && g.Id != selfId);

        return exists
            ? Error.Conflict("module_defect_exists", "This defect type is already in the module.")
            : null;
    }

    // internal, bo korzysta z niego też GetFormTemplate (całe drzewo szablonu)
    internal static FormModuleDefectResponse ToResponse(FormModuleDefect g) => new(
        g.Id, g.ModuleId, g.DefectTypeId, g.SortOrder, g.IsActive, g.CreatedAt, g.UpdatedAt);
}
