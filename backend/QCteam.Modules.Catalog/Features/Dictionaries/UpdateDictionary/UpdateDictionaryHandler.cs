using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Dictionaries.UpdateDictionary;

public class UpdateDictionaryHandler
{
    private readonly IDictionaryService _service;

    public UpdateDictionaryHandler(IDictionaryService service) => _service = service;

    public async Task<Result<DictionaryResponse>> HandleAsync(Guid id, DictionaryRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Error.Validation("name_required", "Dictionary name is required.");

        if (request.Name.Length > 200)
            return Error.Validation("name_too_long", "Name can be at most 200 characters long.");

        return await _service.UpdateAsync(id, request);
    }
}
