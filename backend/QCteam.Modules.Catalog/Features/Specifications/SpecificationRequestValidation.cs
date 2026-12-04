using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Specifications;

// Proste sprawdzenia formatu żądania, wspólne dla Create i Update.
// Zwraca pierwszy znaleziony błąd albo null, gdy żądanie jest poprawne.
internal static class SpecificationRequestValidation
{
    public static Error? Check(SpecificationRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Error.Validation("name_required", "Nazwa normy jest wymagana.");

        if (request.Name.Length > 200)
            return Error.Validation("name_too_long", "Nazwa może mieć maksymalnie 200 znaków.");

        if (string.IsNullOrWhiteSpace(request.Unit))
            return Error.Validation("unit_required", "Jednostka jest wymagana.");

        if (request.Unit.Length > 50)
            return Error.Validation("unit_too_long", "Jednostka może mieć maksymalnie 50 znaków.");

        if (!Enum.IsDefined(request.Basis))
            return Error.Validation("basis_invalid", "Podstawa normy jest niepoprawna (Piece, Cu albo Tu).");

        // norma należy do produktu albo do kategorii: dokładnie jedno z dwóch
        if (request.ProductId is null && request.CategoryId is null)
            return Error.Validation("specification_owner_required", "Norma musi należeć do produktu albo do kategorii.");

        if (request.ProductId is not null && request.CategoryId is not null)
            return Error.Validation("specification_owner_conflict", "Norma może należeć do produktu albo do kategorii, nie do obu naraz.");

        if (request.Min is null && request.Max is null)
            return Error.Validation("limit_required", "Podaj co najmniej jedną granicę normy (min albo max).");

        if (request.Min > request.Max)
            return Error.Validation("limits_invalid", "Minimum nie może być większe od maksimum.");

        return null;
    }
}
