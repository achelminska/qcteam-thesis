using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Dictionaries.ListDictionaries;

public class ListDictionariesHandler
{
    private readonly IDictionaryService _service;

    public ListDictionariesHandler(IDictionaryService service) => _service = service;

    public Task<Result<List<DictionaryResponse>>> HandleAsync(bool includeInactive, CancellationToken ct)
        => _service.ListAsync(includeInactive, ct);
}
