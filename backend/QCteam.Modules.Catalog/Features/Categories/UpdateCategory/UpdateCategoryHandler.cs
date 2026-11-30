using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Categories.UpdateCategory;

public class UpdateCategoryHandler
{
    private readonly ICategoryService _service;

    public UpdateCategoryHandler(ICategoryService service) => _service = service;

    public async Task<Result<CategoryResponse>> HandleAsync(Guid id, CategoryRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Error.Validation("name_required", "Nazwa kategorii jest wymagana.");

        if (request.Name.Length > 200)
            return Error.Validation("name_too_long", "Nazwa może mieć maksymalnie 200 znaków.");

        return await _service.UpdateAsync(id, request, ct);
    }
}
