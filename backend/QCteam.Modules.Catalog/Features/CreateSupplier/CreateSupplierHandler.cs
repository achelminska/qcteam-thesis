using QCteam.Modules.Catalog.Features.Contracts;
using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.CreateSupplier;

public class CreateSupplierHandler
{
    private readonly ISupplierService _service;

    public CreateSupplierHandler(ISupplierService service) => _service = service;

    public async Task<Result<SupplierResponse>> HandleAsync(SupplierRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Error.Validation("name_required", "Nazwa dostawcy jest wymagana.");

        if (request.Name.Length > 200)
            return Error.Validation("name_too_long", "Nazwa może mieć maksymalnie 200 znaków.");

        if (!string.IsNullOrWhiteSpace(request.Email) && !request.Email.Contains('@'))
            return Error.Validation("email_invalid", "Niepoprawny adres e-mail.");


        return await _service.CreateAsync(request, ct);
    }
}