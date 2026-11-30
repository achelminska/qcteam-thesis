using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Categories.DeactivateCategory;

public class DeactivateCategoryHandler
{
    private readonly ICategoryService _service;

    public DeactivateCategoryHandler(ICategoryService service) => _service = service;

    public Task<Result> HandleAsync(Guid id, CancellationToken ct)
        => _service.DeactivateAsync(id, ct);
}
