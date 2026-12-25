using QCteam.Modules.Forms.Domain;

namespace QCteam.Modules.Forms.Features.InspectionTypes;

public record InspectionTypeRequest(
    string Name,
    string? Description,
    string? Color,
    int SortOrder,
    bool AutoAccept,
    bool AllowedByDefault,
    bool HasSummaryStep,
    ReasonMode ReasonMode,
    List<string>? Reasons);

public record InspectionTypeResponse(
    Guid Id,
    string Name,
    string? Description,
    string? Color,
    int SortOrder,
    bool AutoAccept,
    bool AllowedByDefault,
    bool HasSummaryStep,
    ReasonMode ReasonMode,
    List<string> Reasons,
    bool IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    DateTime? DeletedAt);
