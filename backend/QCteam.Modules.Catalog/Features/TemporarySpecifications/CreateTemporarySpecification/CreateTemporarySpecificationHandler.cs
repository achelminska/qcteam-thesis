using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.TemporarySpecifications.CreateTemporarySpecification;

public class CreateTemporarySpecificationHandler
{
    private readonly ITemporarySpecificationService _service;

    public CreateTemporarySpecificationHandler(ITemporarySpecificationService service) => _service = service;

    public async Task<Result<TemporarySpecificationResponse>> HandleAsync(TemporarySpecificationRequest request)
    {
        // cel: istniejąca norma (SpecificationId) albo nazwa normy (SpecName); gdy nie ma SpecificationId, SpecName jest nazwą nowej normy
        if (request.SpecificationId is null && string.IsNullOrWhiteSpace(request.SpecName))
            return Error.Validation("spec_target_required", "Provide an existing specification (specificationId) or a specification name (specName).");

        if (request.SpecName?.Length > 200)
            return Error.Validation("spec_name_too_long", "Specification name can be at most 200 characters long.");

        // dokładnie jeden właściciel: produkt albo kategoria
        if (request.ProductId is null && request.CategoryId is null)
            return Error.Validation("specification_owner_required", "A specification must belong to a product or to a category.");

        if (request.ProductId is not null && request.CategoryId is not null)
            return Error.Validation("specification_owner_conflict", "A specification can belong to a product or to a category, not both.");

        if (string.IsNullOrWhiteSpace(request.Unit))
            return Error.Validation("unit_required", "Unit is required.");

        if (request.Unit.Length > 50)
            return Error.Validation("unit_too_long", "Unit can be at most 50 characters long.");

        if (request.Note?.Length > 500)
            return Error.Validation("note_too_long", "Note can be at most 500 characters long.");

        if (request.Min is null && request.Max is null)
            return Error.Validation("limit_required", "Provide at least one specification limit (min or max).");

        if (request.Min > request.Max)
            return Error.Validation("limits_invalid", "Minimum cannot be greater than maximum.");

        return await _service.CreateAsync(request);
    }
}
