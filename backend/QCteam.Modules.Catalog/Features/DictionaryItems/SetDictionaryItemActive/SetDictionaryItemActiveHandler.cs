using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.DictionaryItems.SetDictionaryItemActive;

public class SetDictionaryItemActiveHandler
{
    private readonly IDictionaryItemService _service;

    public SetDictionaryItemActiveHandler(IDictionaryItemService service) => _service = service;

    public async Task<Result> HandleAsync(Guid dictionaryId, Guid itemId, SetActiveRequest request, CancellationToken ct)
    {
        if (request.IsActive is null)
            return Error.Validation("is_active_required", "Pole isActive jest wymagane (true albo false).");

        return request.IsActive.Value
            ? await _service.ActivateAsync(dictionaryId, itemId, ct)
            : await _service.DeactivateAsync(dictionaryId, itemId, ct);
    }
}
