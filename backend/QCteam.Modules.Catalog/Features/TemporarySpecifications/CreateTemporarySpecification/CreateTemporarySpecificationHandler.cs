using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.TemporarySpecifications.CreateTemporarySpecification;

public class CreateTemporarySpecificationHandler
{
    private readonly ITemporarySpecificationService _service;

    public CreateTemporarySpecificationHandler(ITemporarySpecificationService service) => _service = service;

    public async Task<Result<TemporarySpecificationResponse>> HandleAsync(TemporarySpecificationRequest request, CancellationToken ct)
    {
        // cel: istniejąca norma (SpecificationId) albo nazwa normy (SpecName); gdy nie ma SpecificationId, SpecName jest nazwą nowej normy
        if (request.SpecificationId is null && string.IsNullOrWhiteSpace(request.SpecName))
            return Error.Validation("spec_target_required", "Podaj istniejącą normę (specificationId) albo nazwę normy (specName).");

        if (request.SpecName?.Length > 200)
            return Error.Validation("spec_name_too_long", "Nazwa normy może mieć maksymalnie 200 znaków.");

        // dokładnie jeden właściciel: produkt albo kategoria
        if (request.ProductId is null && request.CategoryId is null)
            return Error.Validation("specification_owner_required", "Norma musi należeć do produktu albo do kategorii.");

        if (request.ProductId is not null && request.CategoryId is not null)
            return Error.Validation("specification_owner_conflict", "Norma może należeć do produktu albo do kategorii, nie do obu naraz.");

        if (string.IsNullOrWhiteSpace(request.Unit))
            return Error.Validation("unit_required", "Jednostka jest wymagana.");

        if (request.Unit.Length > 50)
            return Error.Validation("unit_too_long", "Jednostka może mieć maksymalnie 50 znaków.");

        if (request.Note?.Length > 500)
            return Error.Validation("note_too_long", "Notatka może mieć maksymalnie 500 znaków.");

        if (request.Min is null && request.Max is null)
            return Error.Validation("limit_required", "Podaj co najmniej jedną granicę normy (min albo max).");

        if (request.Min > request.Max)
            return Error.Validation("limits_invalid", "Minimum nie może być większe od maksimum.");

        return await _service.CreateAsync(request, ct);
    }
}
