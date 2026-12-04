using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Specifications;

public interface ISpecificationService
{
    Task<Result<SpecificationResponse>> CreateAsync(SpecificationRequest request, CancellationToken ct);
    Task<Result<SpecificationResponse>> GetAsync(Guid id, CancellationToken ct);
    Task<Result<List<SpecificationResponse>>> ListAsync(Guid? productId, Guid? categoryId, bool includeInactive, CancellationToken ct);
    Task<Result<SpecificationResponse>> UpdateAsync(Guid id, SpecificationRequest request, CancellationToken ct);
    Task<Result> DeactivateAsync(Guid id, CancellationToken ct);
    Task<Result> ActivateAsync(Guid id, CancellationToken ct);
}
