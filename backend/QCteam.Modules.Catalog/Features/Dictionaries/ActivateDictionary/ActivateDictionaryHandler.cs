using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Dictionaries.ActivateDictionary;

public class ActivateDictionaryHandler
{
    private readonly IDictionaryService _service;

    public ActivateDictionaryHandler(IDictionaryService service) => _service = service;

    public Task<Result> HandleAsync(Guid id, CancellationToken ct)
        => _service.ActivateAsync(id, ct);
}
