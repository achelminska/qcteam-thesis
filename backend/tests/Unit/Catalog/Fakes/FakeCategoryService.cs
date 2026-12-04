using QCteam.Modules.Catalog.Features.Categories;
using QCteam.SharedKernel;

namespace Tests.Unit;

public class FakeCategoryService : ICategoryService
{
    public bool CreateCalled { get; private set; }
    public bool UpdateCalled { get; private set; }

    public Task<Result<CategoryResponse>> CreateAsync(CategoryRequest request, CancellationToken ct)
    {
        CreateCalled = true;
        return Task.FromResult<Result<CategoryResponse>>(ToResponse(request));
    }

    public Task<Result<CategoryResponse>> UpdateAsync(Guid id, CategoryRequest request, CancellationToken ct)
    {
        UpdateCalled = true;
        return Task.FromResult<Result<CategoryResponse>>(ToResponse(request));
    }

    public Task<Result<CategoryResponse>> GetAsync(Guid id, CancellationToken ct)
        => throw new NotImplementedException();

    public Task<Result<List<CategoryResponse>>> ListAsync(bool includeInactive, CancellationToken ct)
        => throw new NotImplementedException();

    public Task<Result> DeactivateAsync(Guid id, CancellationToken ct)
        => throw new NotImplementedException();

    public Task<Result> ActivateAsync(Guid id, CancellationToken ct)
        => throw new NotImplementedException();

    private static CategoryResponse ToResponse(CategoryRequest r) => new(
        Guid.NewGuid(), r.Name, r.ParentId, r.SortOrder,
        true, DateTime.UtcNow, DateTime.UtcNow, null);
}
