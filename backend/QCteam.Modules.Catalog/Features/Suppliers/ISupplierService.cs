using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Suppliers;

public interface ISupplierService
{
    Task<Result<SupplierResponse>> CreateAsync(SupplierRequest request);
    Task<Result<SupplierResponse>> GetAsync(Guid id, CancellationToken ct);
    Task<Result<List<SupplierResponse>>> ListAsync(string? search, bool includeInactive, CancellationToken ct);
    Task<Result<SupplierResponse>> UpdateAsync(Guid id, SupplierRequest request);
    Task<Result> DeactivateAsync(Guid id);
    Task<Result> ActivateAsync(Guid id);
}
