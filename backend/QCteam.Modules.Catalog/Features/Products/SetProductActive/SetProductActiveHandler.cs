using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Products.SetProductActive;

public class SetProductActiveHandler
{
    private readonly IProductService _service;

    public SetProductActiveHandler(IProductService service) => _service = service;

    public async Task<Result> HandleAsync(Guid id, SetActiveRequest request, CancellationToken ct)
    {
        if (request.IsActive is null)
            return Error.Validation("is_active_required", "Pole isActive jest wymagane (true albo false).");

        return request.IsActive.Value
            ? await _service.ActivateAsync(id, ct)
            : await _service.DeactivateAsync(id, ct);
    }
}
