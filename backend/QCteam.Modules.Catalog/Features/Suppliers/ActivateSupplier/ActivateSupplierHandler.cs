using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Suppliers.ActivateSupplier;

public class ActivateSupplierHandler
{
    private readonly ISupplierService _service;

    public ActivateSupplierHandler(ISupplierService service) => _service = service;

    public Task<Result> HandleAsync(Guid id, CancellationToken ct)
        => _service.ActivateAsync(id, ct);
}
