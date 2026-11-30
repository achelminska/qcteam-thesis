using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Categories.DeleteCategory;

public class DeleteCategoryHandler
{
    private readonly ICategoryService _service;

    public DeleteCategoryHandler(ICategoryService service) => _service = service;

    public Task<Result> HandleAsync(Guid id, CancellationToken ct)
        => _service.DeleteAsync(id, ct);
}
