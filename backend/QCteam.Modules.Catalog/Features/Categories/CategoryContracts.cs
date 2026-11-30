namespace QCteam.Modules.Catalog.Features.Categories;

public record CategoryRequest(
    string Name,
    Guid? ParentId,
    int SortOrder);

public record CategoryResponse(
    Guid Id,
    string Name,
    Guid? ParentId,
    int SortOrder,
    bool IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    DateTime? DeletedAt);
