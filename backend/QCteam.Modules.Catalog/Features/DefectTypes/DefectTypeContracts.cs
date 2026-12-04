namespace QCteam.Modules.Catalog.Features.DefectTypes;

public record DefectTypeRequest(
    Guid? ParentId,
    string Name,
    decimal Tolerance,
    Guid? CategoryId,
    Guid? ProductId);

public record DefectTypeResponse(
    Guid Id,
    Guid? ParentId,
    string Name,
    decimal Tolerance,
    Guid? CategoryId,
    Guid? ProductId,
    bool IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    DateTime? DeletedAt);
