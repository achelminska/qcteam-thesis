using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.DefectTypes.SetDefectTypeActive;

public class SetDefectTypeActiveHandler
{
    private readonly IDefectTypeService _service;

    public SetDefectTypeActiveHandler(IDefectTypeService service) => _service = service;

    public async Task<Result> HandleAsync(Guid id, SetActiveRequest request, CancellationToken ct)
    {
        if (request.IsActive is null)
            return Error.Validation("is_active_required", "Pole isActive jest wymagane (true albo false).");

        return request.IsActive.Value
            ? await _service.ActivateAsync(id, ct)
            : await _service.DeactivateAsync(id, ct);
    }
}
