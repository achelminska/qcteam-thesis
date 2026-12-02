using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Dictionaries.GetDictionary;

public class GetDictionaryHandler
{
    private readonly IDictionaryService _service;

    public GetDictionaryHandler(IDictionaryService service) => _service = service;

    public Task<Result<DictionaryResponse>> HandleAsync(Guid id, CancellationToken ct)
        => _service.GetAsync(id, ct);
}
