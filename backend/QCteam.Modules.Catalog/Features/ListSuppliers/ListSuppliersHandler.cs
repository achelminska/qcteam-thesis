using QCteam.Modules.Catalog.Features.Contracts;
using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.ListSuppliers;

public class ListSuppliersHandler
{
    private readonly ISupplierService _service;

    public ListSuppliersHandler(ISupplierService service) => _service = service;

    public Task<Result<List<SupplierResponse>>> HandleAsync(CancellationToken ct)
        => _service.ListAsync(ct);
}