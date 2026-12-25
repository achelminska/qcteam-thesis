namespace QCteam.Modules.Forms.Features.FormModuleDefects;

public record FormModuleDefectRequest(
    Guid DefectTypeId,
    int SortOrder);

public record FormModuleDefectResponse(
    Guid Id,
    Guid ModuleId,
    Guid DefectTypeId,
    int SortOrder,
    bool IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt);
