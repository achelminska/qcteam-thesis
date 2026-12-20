using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Suppliers.CreateSupplier;

public class CreateSupplierHandler
{
    private readonly ISupplierService _service;

    public CreateSupplierHandler(ISupplierService service) => _service = service;

    public async Task<Result<SupplierResponse>> HandleAsync(SupplierRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Error.Validation("name_required", "Supplier name is required.");

        if (request.Name.Length > 200)
            return Error.Validation("name_too_long", "Name can be at most 200 characters long.");

        if (!string.IsNullOrWhiteSpace(request.Email) && !request.Email.Contains('@'))
            return Error.Validation("email_invalid", "Invalid email address.");


        return await _service.CreateAsync(request);
    }
}