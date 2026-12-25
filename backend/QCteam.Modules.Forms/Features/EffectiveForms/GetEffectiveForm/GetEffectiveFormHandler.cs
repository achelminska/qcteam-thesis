using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.EffectiveForms.GetEffectiveForm;

public class GetEffectiveFormHandler
{
    private readonly IEffectiveFormService _service;

    public GetEffectiveFormHandler(IEffectiveFormService service) => _service = service;

    public Task<Result<EffectiveFormResponse>> HandleAsync(Guid inspectionTypeId, Guid? categoryId, Guid? productId, CancellationToken ct)
    {
        if (inspectionTypeId == Guid.Empty)
            return Task.FromResult<Result<EffectiveFormResponse>>(
                Error.Validation("inspection_type_required", "Inspection type is required."));

        // formularz składamy dla produktu albo dla kategorii, nie dla obu naraz
        if (categoryId is not null && productId is not null)
            return Task.FromResult<Result<EffectiveFormResponse>>(
                Error.Validation("form_target_conflict", "Give either a category or a product, not both."));

        return _service.GetAsync(inspectionTypeId, categoryId, productId, ct);
    }
}
