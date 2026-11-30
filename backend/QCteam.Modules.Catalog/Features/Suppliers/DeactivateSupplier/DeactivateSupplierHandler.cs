using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Suppliers.DeactivateSupplier;

public class DeactivateSupplierHandler
{
    private readonly ISupplierService _service;

    public DeactivateSupplierHandler(ISupplierService service) => _service = service;

    public Task<Result> HandleAsync(Guid id, CancellationToken ct)
        => _service.DeactivateAsync(id, ct);
}
