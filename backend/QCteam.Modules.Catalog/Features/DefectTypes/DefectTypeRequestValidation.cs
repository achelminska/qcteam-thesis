using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.DefectTypes;

// Proste sprawdzenia formatu żądania, wspólne dla Create i Update.
// Zwraca pierwszy znaleziony błąd albo null, gdy żądanie jest poprawne.
internal static class DefectTypeRequestValidation
{
    public static Error? Check(DefectTypeRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Error.Validation("name_required", "Defect name is required.");

        if (request.Name.Length > 200)
            return Error.Validation("name_too_long", "Name can be at most 200 characters long.");

        if (request.Tolerance < 0)
            return Error.Validation("tolerance_invalid", "Tolerance cannot be negative.");

        // usterka jest ogólna albo przypisana do kategorii albo do produktu, nie do obu naraz
        if (request.CategoryId is not null && request.ProductId is not null)
            return Error.Validation("defect_scope_conflict", "A defect can be assigned to a category or to a product, not both.");

        return null;
    }
}
