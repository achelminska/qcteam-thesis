using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Categories;

public interface ICategoryService
{
    Task<Result<CategoryResponse>> CreateAsync(CategoryRequest request, CancellationToken ct);
    Task<Result<CategoryResponse>> GetAsync(Guid id, CancellationToken ct);
    Task<Result<List<CategoryResponse>>> ListAsync(bool includeInactive, CancellationToken ct);
    Task<Result<CategoryResponse>> UpdateAsync(Guid id, CategoryRequest request, CancellationToken ct);
    Task<Result> DeactivateAsync(Guid id, CancellationToken ct);
    Task<Result> ActivateAsync(Guid id, CancellationToken ct);
}
