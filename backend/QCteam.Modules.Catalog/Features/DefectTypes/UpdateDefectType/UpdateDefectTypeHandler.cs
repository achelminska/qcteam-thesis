using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.DefectTypes.UpdateDefectType;

public class UpdateDefectTypeHandler
{
    private readonly IDefectTypeService _service;

    public UpdateDefectTypeHandler(IDefectTypeService service) => _service = service;

    public async Task<Result<DefectTypeResponse>> HandleAsync(Guid id, DefectTypeRequest request, CancellationToken ct)
    {
        var error = DefectTypeRequestValidation.Check(request);
        if (error is not null)
            return error;

        return await _service.UpdateAsync(id, request, ct);
    }
}
