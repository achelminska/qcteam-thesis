namespace QCteam.Modules.Catalog.Features.DictionaryItems;

public record DictionaryItemRequest(string Value, int SortOrder);

public record DictionaryItemResponse(
    Guid Id,
    Guid DictionaryId,
    string Value,
    int SortOrder,
    bool IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    DateTime? DeletedAt);
