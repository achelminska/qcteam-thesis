using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Suppliers.ListSuppliers;

public class ListSuppliersHandler
{
    private readonly ISupplierService _service;

    public ListSuppliersHandler(ISupplierService service) => _service = service;

    public Task<Result<List<SupplierResponse>>> HandleAsync(string? search, bool includeInactive, CancellationToken ct)
        => _service.ListAsync(search, includeInactive, ct);
}
