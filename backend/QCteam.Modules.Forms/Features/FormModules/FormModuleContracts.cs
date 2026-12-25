namespace QCteam.Modules.Forms.Features.FormModules;

public record FormModuleRequest(
    string Name,
    int SortOrder);

public record FormModuleResponse(
    Guid Id,
    Guid TemplateId,
    string Name,
    int SortOrder,
    bool IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt);
