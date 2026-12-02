using QCteam.Modules.Catalog.Features.DictionaryItems;
using QCteam.SharedKernel;

namespace Tests.Unit;

public class FakeDictionaryItemService : IDictionaryItemService
{
    public bool CreateCalled { get; private set; }
    public bool UpdateCalled { get; private set; }

    public Task<Result<DictionaryItemResponse>> CreateAsync(Guid dictionaryId, DictionaryItemRequest request, CancellationToken ct)
    {
        CreateCalled = true;
        return Task.FromResult<Result<DictionaryItemResponse>>(ToResponse(dictionaryId, request));
    }

    public Task<Result<DictionaryItemResponse>> UpdateAsync(Guid dictionaryId, Guid itemId, DictionaryItemRequest request, CancellationToken ct)
    {
        UpdateCalled = true;
        return Task.FromResult<Result<DictionaryItemResponse>>(ToResponse(dictionaryId, request));
    }

    public Task<Result<List<DictionaryItemResponse>>> ListAsync(Guid dictionaryId, bool includeInactive, CancellationToken ct)
        => throw new NotImplementedException();

    public Task<Result> DeactivateAsync(Guid dictionaryId, Guid itemId, CancellationToken ct)
        => throw new NotImplementedException();

    public Task<Result> ActivateAsync(Guid dictionaryId, Guid itemId, CancellationToken ct)
        => throw new NotImplementedException();

    private static DictionaryItemResponse ToResponse(Guid dictionaryId, DictionaryItemRequest r) => new(
        Guid.NewGuid(), dictionaryId, r.Value, r.SortOrder, true, DateTime.UtcNow, DateTime.UtcNow, null);
}
