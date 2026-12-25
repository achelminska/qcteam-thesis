using QCteam.SharedKernel;

namespace QCteam.Modules.Inspections.Features.Pallets;

// Numery palet: porządkowanie i sprawdzenie formatu.
public static class PalletNumbers
{
    public const int MaxLength = 50;

    // moje założenie (v2.7 tego nie określa): limit chroni przed zalaniem bazy
    public const int MaxPerInspection = 100;

    // Przycina spacje, zamienia na wielkie litery, usuwa puste i powtórzone (kolejność zostaje).
    public static List<string> Normalize(IEnumerable<string>? numbers) =>
        (numbers ?? [])
            .Select(n => n.Trim().ToUpperInvariant())
            .Where(n => n.Length > 0)
            .Distinct()
            .ToList();

    public static Error? Check(IEnumerable<string>? numbers)
    {
        var normalized = Normalize(numbers);

        if (normalized.Count > MaxPerInspection)
            return Error.Validation("too_many_pallets", $"An inspection can have at most {MaxPerInspection} pallets.");

        if (normalized.Any(n => n.Length > MaxLength))
            return Error.Validation("pallet_number_too_long", $"A pallet number can be at most {MaxLength} characters long.");

        return null;
    }
}
