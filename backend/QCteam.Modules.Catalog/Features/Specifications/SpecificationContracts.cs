using QCteam.Modules.Catalog.Domain;

namespace QCteam.Modules.Catalog.Features.Specifications;

public record SpecificationRequest(
    Guid? ProductId,
    Guid? CategoryId,
    string Name,
    string Unit,
    SpecificationBasis Basis,
    decimal? Min,
    decimal? Max);

public record SpecificationResponse(
    Guid Id,
    Guid? ProductId,
    Guid? CategoryId,
    string Name,
    string Unit,
    SpecificationBasis Basis,
    decimal? Min,
    decimal? Max,
    bool IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    DateTime? DeletedAt);
