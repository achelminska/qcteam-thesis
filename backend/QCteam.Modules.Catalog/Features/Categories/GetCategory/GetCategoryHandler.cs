using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Categories.GetCategory;

public class GetCategoryHandler
{
    private readonly ICategoryService _service;

    public GetCategoryHandler(ICategoryService service) => _service = service;

    public Task<Result<CategoryResponse>> HandleAsync(Guid id, CancellationToken ct)
        => _service.GetAsync(id, ct);
}
