using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Categories;

public interface ICategoryService
{
    Task<Result<CategoryResponse>> CreateAsync(CategoryRequest request);
    Task<Result<CategoryResponse>> GetAsync(Guid id, CancellationToken ct);
    Task<Result<List<CategoryResponse>>> ListAsync(bool includeInactive, CancellationToken ct);
    Task<Result<CategoryResponse>> UpdateAsync(Guid id, CategoryRequest request);
    Task<Result> DeactivateAsync(Guid id);
    Task<Result> ActivateAsync(Guid id);
}
