using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Suppliers.DeleteSupplier;

public class DeleteSupplierHandler
{
    private readonly ISupplierService _service;

    public DeleteSupplierHandler(ISupplierService service) => _service = service;

    public Task<Result> HandleAsync(Guid id, CancellationToken ct)
        => _service.DeleteAsync(id, ct);
}