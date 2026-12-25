using QCteam.Modules.Forms.Domain;
using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.FormTemplates.CreateFormTemplate;

public class CreateFormTemplateHandler
{
    private readonly IFormTemplateService _service;

    public CreateFormTemplateHandler(IFormTemplateService service) => _service = service;

    public async Task<Result<FormTemplateSummary>> HandleAsync(FormTemplateRequest request)
    {
        if (request.InspectionTypeId == Guid.Empty)
            return Error.Validation("inspection_type_required", "Inspection type is required.");

        // cel warstwy idzie w parze z jej rodzajem (to samo pilnuje CHECK w bazie)
        var targetError = request.Scope switch
        {
            FormTemplateScope.Global when request.CategoryId is not null || request.ProductId is not null =>
                Error.Validation("form_template_target", "A global form template has no category or product."),
            FormTemplateScope.Category when request.CategoryId is null || request.CategoryId == Guid.Empty || request.ProductId is not null =>
                Error.Validation("form_template_target", "A category form template needs a category and no product."),
            FormTemplateScope.Product when request.ProductId is null || request.ProductId == Guid.Empty || request.CategoryId is not null =>
                Error.Validation("form_template_target", "A product form template needs a product and no category."),
            _ => null
        };

        if (targetError is not null)
            return targetError;

        return await _service.CreateAsync(request);
    }
}
