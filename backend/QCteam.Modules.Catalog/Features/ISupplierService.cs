using QCteam.Modules.Catalog.Features.Contracts;
using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features;

public interface ISupplierService
{
    Task<Result<SupplierResponse>> CreateAsync(SupplierRequest request, CancellationToken ct);
    Task<Result<SupplierResponse>> GetAsync(Guid id, CancellationToken ct);
    Task<Result<List<SupplierResponse>>> ListAsync(string? search, CancellationToken ct);
    Task<Result<SupplierResponse>> UpdateAsync(Guid id, SupplierRequest request, CancellationToken ct);
    Task<Result> DeleteAsync(Guid id, CancellationToken ct);

}