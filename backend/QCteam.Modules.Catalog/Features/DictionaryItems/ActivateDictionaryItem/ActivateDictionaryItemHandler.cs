using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.DictionaryItems.ActivateDictionaryItem;

public class ActivateDictionaryItemHandler
{
    private readonly IDictionaryItemService _service;

    public ActivateDictionaryItemHandler(IDictionaryItemService service) => _service = service;

    public Task<Result> HandleAsync(Guid dictionaryId, Guid itemId, CancellationToken ct)
        => _service.ActivateAsync(dictionaryId, itemId, ct);
}
