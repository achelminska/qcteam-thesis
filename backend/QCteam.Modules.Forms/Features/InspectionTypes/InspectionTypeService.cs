using Microsoft.EntityFrameworkCore;
using QCteam.Modules.Forms.Domain;
using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.InspectionTypes;

public class InspectionTypeService : IInspectionTypeService
{
    private readonly IAppDbContext _db;

    public InspectionTypeService(IAppDbContext db) => _db = db;

    public async Task<Result<InspectionTypeResponse>> CreateAsync(InspectionTypeRequest request)
    {
        var name = request.Name.Trim();

        if (await _db.Set<InspectionType>().AnyAsync(t => t.Name == name))
            return Error.Conflict("inspection_type_name_taken", "An inspection type with this name already exists.");

        var type = new InspectionType();
        Apply(type, request, name);

        _db.Set<InspectionType>().Add(type);
        await _db.SaveChangesAsync();

        return ToResponse(type);
    }

    public async Task<Result<InspectionTypeResponse>> GetAsync(Guid id, CancellationToken ct)
    {
        var type = await _db.Set<InspectionType>().AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, ct);

        if (type is null)
            return Error.NotFound("inspection_type_not_found", "Inspection type not found.");

        return ToResponse(type);
    }

    public async Task<Result<List<InspectionTypeResponse>>> ListAsync(bool includeInactive, CancellationToken ct)
    {
        var query = _db.Set<InspectionType>().AsNoTracking();

        // domyślnie tylko aktywne; nieaktywne (dezaktywowane) są widoczne na życzenie
        if (!includeInactive)
            query = query.Where(t => t.IsActive);

        var types = await query
            .OrderBy(t => t.SortOrder)
            .ThenBy(t => t.Name)
            .ToListAsync(ct);

        return types.Select(ToResponse).ToList();
    }

    public async Task<Result<InspectionTypeResponse>> UpdateAsync(Guid id, InspectionTypeRequest request)
    {
        var type = await _db.Set<InspectionType>().FirstOrDefaultAsync(t => t.Id == id);

        if (type is null)
            return Error.NotFound("inspection_type_not_found", "Inspection type not found.");

        var name = request.Name.Trim();

        if (await _db.Set<InspectionType>().AnyAsync(t => t.Name == name && t.Id != id))
            return Error.Conflict("inspection_type_name_taken", "An inspection type with this name already exists.");

        Apply(type, request, name);

        await _db.SaveChangesAsync();

        return ToResponse(type);
    }

    public async Task<Result> DeactivateAsync(Guid id)
    {
        var type = await _db.Set<InspectionType>().FirstOrDefaultAsync(t => t.Id == id);

        if (type is null)
            return Error.NotFound("inspection_type_not_found", "Inspection type not found.");

        type.IsActive = false;

        await _db.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result> ActivateAsync(Guid id)
    {
        var type = await _db.Set<InspectionType>().FirstOrDefaultAsync(t => t.Id == id);

        if (type is null)
            return Error.NotFound("inspection_type_not_found", "Inspection type not found.");

        type.IsActive = true;

        await _db.SaveChangesAsync();

        return Result.Success();
    }

    // Wspólne przepisanie pól dla Create i Update.
    private static void Apply(InspectionType type, InspectionTypeRequest request, string name)
    {
        type.Name = name;
        type.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        type.Color = string.IsNullOrWhiteSpace(request.Color) ? null : request.Color;
        type.SortOrder = request.SortOrder;
        type.AutoAccept = request.AutoAccept;
        type.AllowedByDefault = request.AllowedByDefault;
        type.HasSummaryStep = request.HasSummaryStep;
        type.ReasonMode = request.ReasonMode;
        type.Reasons = (request.Reasons ?? new List<string>()).Select(r => r.Trim()).ToList();
    }

    private static InspectionTypeResponse ToResponse(InspectionType t) => new(
        t.Id, t.Name, t.Description, t.Color, t.SortOrder, t.AutoAccept, t.AllowedByDefault,
        t.HasSummaryStep, t.ReasonMode, t.Reasons,
        t.IsActive, t.CreatedAt, t.UpdatedAt, t.DeletedAt);
}
