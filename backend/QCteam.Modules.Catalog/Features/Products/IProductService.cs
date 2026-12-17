using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Products;

public interface IProductService
{
    Task<Result<ProductResponse>> CreateAsync(ProductRequest request);
    Task<Result<ProductResponse>> GetAsync(Guid id, CancellationToken ct);
    Task<Result<List<ProductResponse>>> ListAsync(string? search, bool includeInactive, CancellationToken ct);
    Task<Result<ProductResponse>> UpdateAsync(Guid id, ProductRequest request);
    Task<Result> DeactivateAsync(Guid id);
    Task<Result> ActivateAsync(Guid id);
}
