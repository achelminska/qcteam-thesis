using QCteam.SharedKernel;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.DictionaryItems.SetDictionaryItemActive;

public class SetDictionaryItemActiveHandler
{
    private readonly IDictionaryItemService _service;

    public SetDictionaryItemActiveHandler(IDictionaryItemService service) => _service = service;

    public async Task<Result> HandleAsync(Guid dictionaryId, Guid itemId, SetActiveRequest request)
    {
        if (request.IsActive is null)
            return Error.Validation("is_active_required", "The isActive field is required (true or false).");

        return request.IsActive.Value
            ? await _service.ActivateAsync(dictionaryId, itemId)
            : await _service.DeactivateAsync(dictionaryId, itemId);
    }
}
