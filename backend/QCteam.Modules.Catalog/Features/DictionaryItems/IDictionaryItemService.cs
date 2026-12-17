using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.DictionaryItems;

public interface IDictionaryItemService
{
    Task<Result<DictionaryItemResponse>> CreateAsync(Guid dictionaryId, DictionaryItemRequest request);
    Task<Result<List<DictionaryItemResponse>>> ListAsync(Guid dictionaryId, bool includeInactive, CancellationToken ct);
    Task<Result<DictionaryItemResponse>> UpdateAsync(Guid dictionaryId, Guid itemId, DictionaryItemRequest request);
    Task<Result> DeactivateAsync(Guid dictionaryId, Guid itemId);
    Task<Result> ActivateAsync(Guid dictionaryId, Guid itemId);
}
