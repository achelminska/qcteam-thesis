using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.DictionaryItems.ListDictionaryItems;

public class ListDictionaryItemsHandler
{
    private readonly IDictionaryItemService _service;

    public ListDictionaryItemsHandler(IDictionaryItemService service) => _service = service;

    public Task<Result<List<DictionaryItemResponse>>> HandleAsync(Guid dictionaryId, bool includeInactive, CancellationToken ct)
        => _service.ListAsync(dictionaryId, includeInactive, ct);
}
