using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Dictionaries.UpdateDictionary;

public class UpdateDictionaryHandler
{
    private readonly IDictionaryService _service;

    public UpdateDictionaryHandler(IDictionaryService service) => _service = service;

    public async Task<Result<DictionaryResponse>> HandleAsync(Guid id, DictionaryRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Error.Validation("name_required", "Nazwa słownika jest wymagana.");

        if (request.Name.Length > 200)
            return Error.Validation("name_too_long", "Nazwa może mieć maksymalnie 200 znaków.");

        return await _service.UpdateAsync(id, request, ct);
    }
}
