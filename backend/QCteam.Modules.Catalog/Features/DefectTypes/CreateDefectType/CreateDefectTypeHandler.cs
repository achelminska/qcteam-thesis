using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.DefectTypes.CreateDefectType;

public class CreateDefectTypeHandler
{
    private readonly IDefectTypeService _service;

    public CreateDefectTypeHandler(IDefectTypeService service) => _service = service;

    public async Task<Result<DefectTypeResponse>> HandleAsync(DefectTypeRequest request, CancellationToken ct)
    {
        var error = DefectTypeRequestValidation.Check(request);
        if (error is not null)
            return error;

        return await _service.CreateAsync(request, ct);
    }
}
