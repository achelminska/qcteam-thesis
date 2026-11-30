using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Categories.ActivateCategory;

public class ActivateCategoryHandler
{
    private readonly ICategoryService _service;

    public ActivateCategoryHandler(ICategoryService service) => _service = service;

    public Task<Result> HandleAsync(Guid id, CancellationToken ct)
        => _service.ActivateAsync(id, ct);
}
