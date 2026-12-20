using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Specifications;

// Proste sprawdzenia formatu żądania, wspólne dla Create i Update.
// Zwraca pierwszy znaleziony błąd albo null, gdy żądanie jest poprawne.
internal static class SpecificationRequestValidation
{
    public static Error? Check(SpecificationRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Error.Validation("name_required", "Specification name is required.");

        if (request.Name.Length > 200)
            return Error.Validation("name_too_long", "Name can be at most 200 characters long.");

        if (string.IsNullOrWhiteSpace(request.Unit))
            return Error.Validation("unit_required", "Unit is required.");

        if (request.Unit.Length > 50)
            return Error.Validation("unit_too_long", "Unit can be at most 50 characters long.");

        if (!Enum.IsDefined(request.Basis))
            return Error.Validation("basis_invalid", "The specification basis is invalid (Piece, Cu or Tu).");

        // norma należy do produktu albo do kategorii: dokładnie jedno z dwóch
        if (request.ProductId is null && request.CategoryId is null)
            return Error.Validation("specification_owner_required", "A specification must belong to a product or to a category.");

        if (request.ProductId is not null && request.CategoryId is not null)
            return Error.Validation("specification_owner_conflict", "A specification can belong to a product or to a category, not both.");

        if (request.Min is null && request.Max is null)
            return Error.Validation("limit_required", "Provide at least one specification limit (min or max).");

        if (request.Min > request.Max)
            return Error.Validation("limits_invalid", "Minimum cannot be greater than maximum.");

        return null;
    }
}
