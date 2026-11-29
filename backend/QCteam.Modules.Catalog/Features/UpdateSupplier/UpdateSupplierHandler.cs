using QCteam.Modules.Catalog.Features.Contracts;
using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.UpdateSupplier;

public class UpdateSupplierHandler
{
    private readonly ISupplierService _service;

    public UpdateSupplierHandler(ISupplierService service) => _service = service;

    public Task<Result<SupplierResponse>> HandleAsync(Guid id, SupplierRequest request, CancellationToken ct)
        => _service.UpdateAsync(id, request, ct);
}