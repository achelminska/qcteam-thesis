using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.DictionaryItems.DeactivateDictionaryItem;

public class DeactivateDictionaryItemHandler
{
    private readonly IDictionaryItemService _service;

    public DeactivateDictionaryItemHandler(IDictionaryItemService service) => _service = service;

    public Task<Result> HandleAsync(Guid dictionaryId, Guid itemId, CancellationToken ct)
        => _service.DeactivateAsync(dictionaryId, itemId, ct);
}
