using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Categories.ListCategories;

public class ListCategoriesHandler
{
    private readonly ICategoryService _service;

    public ListCategoriesHandler(ICategoryService service) => _service = service;

    public Task<Result<List<CategoryResponse>>> HandleAsync(CancellationToken ct)
        => _service.ListAsync(ct);
}
