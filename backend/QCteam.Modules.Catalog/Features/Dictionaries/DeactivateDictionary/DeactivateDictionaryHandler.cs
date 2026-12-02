using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Dictionaries.DeactivateDictionary;

public class DeactivateDictionaryHandler
{
    private readonly IDictionaryService _service;

    public DeactivateDictionaryHandler(IDictionaryService service) => _service = service;

    public Task<Result> HandleAsync(Guid id, CancellationToken ct)
        => _service.DeactivateAsync(id, ct);
}
