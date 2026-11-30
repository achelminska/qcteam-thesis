namespace QCteam.Modules.Catalog.Features.Products;

public record ProductRequest(
    string ArticleId,
    string Name,
    Guid CategoryId,
    bool IsBio,
    string? BarcodeCu,
    string? BarcodeTu,
    int? CusPerTu,
    int? PiecesPerCu,
    decimal? WeightPerCu,
    string? ConsumerAppUrl);

public record ProductResponse(
    Guid Id,
    string ArticleId,
    string Name,
    Guid CategoryId,
    bool IsBio,
    string? BarcodeCu,
    string? BarcodeTu,
    int? CusPerTu,
    int? PiecesPerCu,
    decimal? WeightPerCu,
    string? ConsumerAppUrl,
    bool IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    DateTime? DeletedAt);
