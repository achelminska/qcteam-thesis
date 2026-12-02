namespace QCteam.Modules.Catalog.Features.ProductSuppliers;

public record ProductSupplierRequest(Guid SupplierId);

public record ProductSupplierResponse(
    Guid Id,
    Guid ProductId,
    Guid SupplierId,
    string SupplierName,
    bool SupplierIsActive,
    DateTime CreatedAt);
