using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.DictionaryItems;

public interface IDictionaryItemService
{
    Task<Result<DictionaryItemResponse>> CreateAsync(Guid dictionaryId, DictionaryItemRequest request, CancellationToken ct);
    Task<Result<List<DictionaryItemResponse>>> ListAsync(Guid dictionaryId, bool includeInactive, CancellationToken ct);
    Task<Result<DictionaryItemResponse>> UpdateAsync(Guid dictionaryId, Guid itemId, DictionaryItemRequest request, CancellationToken ct);
    Task<Result> DeactivateAsync(Guid dictionaryId, Guid itemId, CancellationToken ct);
    Task<Result> ActivateAsync(Guid dictionaryId, Guid itemId, CancellationToken ct);
}
