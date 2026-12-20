using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.DictionaryItems.UpdateDictionaryItem;

public class UpdateDictionaryItemHandler
{
    private readonly IDictionaryItemService _service;

    public UpdateDictionaryItemHandler(IDictionaryItemService service) => _service = service;

    public async Task<Result<DictionaryItemResponse>> HandleAsync(Guid dictionaryId, Guid itemId, DictionaryItemRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Value))
            return Error.Validation("value_required", "Item value is required.");

        if (request.Value.Length > 200)
            return Error.Validation("value_too_long", "Value can be at most 200 characters long.");

        return await _service.UpdateAsync(dictionaryId, itemId, request);
    }
}
