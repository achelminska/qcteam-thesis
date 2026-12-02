namespace QCteam.Modules.Catalog.Features.Dictionaries;

public record DictionaryRequest(string Name);

public record DictionaryResponse(
    Guid Id,
    string Name,
    bool IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    DateTime? DeletedAt);
