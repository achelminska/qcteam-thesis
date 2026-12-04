using QCteam.Modules.Catalog.Domain;

namespace QCteam.Modules.Catalog.Features.TemporarySpecifications;

public record TemporarySpecificationRequest(
    Guid? SpecificationId,
    string? SpecName,
    Guid? ProductId,
    Guid? CategoryId,
    decimal? Min,
    decimal? Max,
    string Unit,
    string? Note,
    DateTime ExpiresAt);

public record TemporarySpecificationResponse(
    Guid Id,
    Guid? SpecificationId,
    string? SpecName,
    Guid? ProductId,
    Guid? CategoryId,
    decimal? Min,
    decimal? Max,
    string Unit,
    string? Note,
    DateTime ExpiresAt,
    DateTime? EndedAt,
    SpecificationEndedHow? EndedHow,
    bool IsCurrent,
    DateTime CreatedAt,
    DateTime UpdatedAt);
