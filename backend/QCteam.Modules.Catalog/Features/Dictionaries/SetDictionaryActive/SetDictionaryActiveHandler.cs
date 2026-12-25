using QCteam.SharedKernel;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.Dictionaries.SetDictionaryActive;

public class SetDictionaryActiveHandler
{
    private readonly IDictionaryService _service;

    public SetDictionaryActiveHandler(IDictionaryService service) => _service = service;

    public async Task<Result> HandleAsync(Guid id, SetActiveRequest request)
    {
        if (request.IsActive is null)
            return Error.Validation("is_active_required", "The isActive field is required (true or false).");

        return request.IsActive.Value
            ? await _service.ActivateAsync(id)
            : await _service.DeactivateAsync(id);
    }
}
