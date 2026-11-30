using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Suppliers;

public interface ISupplierService
{
    Task<Result<SupplierResponse>> CreateAsync(SupplierRequest request, CancellationToken ct);
    Task<Result<SupplierResponse>> GetAsync(Guid id, CancellationToken ct);
    Task<Result<List<SupplierResponse>>> ListAsync(string? search, bool includeInactive, CancellationToken ct);
    Task<Result<SupplierResponse>> UpdateAsync(Guid id, SupplierRequest request, CancellationToken ct);
    Task<Result> DeactivateAsync(Guid id, CancellationToken ct);
    Task<Result> ActivateAsync(Guid id, CancellationToken ct);
}
