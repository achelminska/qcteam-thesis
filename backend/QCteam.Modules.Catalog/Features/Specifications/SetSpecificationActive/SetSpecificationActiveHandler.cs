using QCteam.SharedKernel;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.Specifications.SetSpecificationActive;

public class SetSpecificationActiveHandler
{
    private readonly ISpecificationService _service;

    public SetSpecificationActiveHandler(ISpecificationService service) => _service = service;

    public async Task<Result> HandleAsync(Guid id, SetActiveRequest request)
    {
        if (request.IsActive is null)
            return Error.Validation("is_active_required", "The isActive field is required (true or false).");

        return request.IsActive.Value
            ? await _service.ActivateAsync(id)
            : await _service.DeactivateAsync(id);
    }
}
