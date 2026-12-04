using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.DefectTypes;

// Proste sprawdzenia formatu żądania, wspólne dla Create i Update.
// Zwraca pierwszy znaleziony błąd albo null, gdy żądanie jest poprawne.
internal static class DefectTypeRequestValidation
{
    public static Error? Check(DefectTypeRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Error.Validation("name_required", "Nazwa usterki jest wymagana.");

        if (request.Name.Length > 200)
            return Error.Validation("name_too_long", "Nazwa może mieć maksymalnie 200 znaków.");

        if (request.Tolerance < 0)
            return Error.Validation("tolerance_invalid", "Tolerancja nie może być ujemna.");

        // usterka jest ogólna albo przypisana do kategorii albo do produktu, nie do obu naraz
        if (request.CategoryId is not null && request.ProductId is not null)
            return Error.Validation("defect_scope_conflict", "Usterka może być przypisana do kategorii albo do produktu, nie do obu naraz.");

        return null;
    }
}
