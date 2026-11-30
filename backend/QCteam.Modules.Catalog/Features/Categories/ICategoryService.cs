using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Categories;

public interface ICategoryService
{
    Task<Result<CategoryResponse>> CreateAsync(CategoryRequest request, CancellationToken ct);
    Task<Result<CategoryResponse>> GetAsync(Guid id, CancellationToken ct);
    Task<Result<List<CategoryResponse>>> ListAsync(CancellationToken ct);
    Task<Result<CategoryResponse>> UpdateAsync(Guid id, CategoryRequest request, CancellationToken ct);
    Task<Result> DeleteAsync(Guid id, CancellationToken ct);
}
