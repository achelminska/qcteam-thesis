using QCteam.Modules.Inspections.Domain;

namespace QCteam.Modules.Inspections.Features.Inspections;

// Procent usterki w próbce, zależnie od trybu uwagi. Sumy próbki: CU = TU × CU/TU, sztuki = CU × szt./CU,
// waga = CU × waga/CU. Gdy brakuje danych próbki do wybranego trybu albo suma jest zerowa, wynik to 0.
public static class RemarkPercent
{
    public static decimal Calculate(
        RemarkMode mode, decimal rawValue, int? sampleTu, int? sampleCusPerTu, int? samplePiecesPerCu, decimal? sampleWeightPerCu)
    {
        decimal? totalCus = sampleTu is null || sampleCusPerTu is null ? null : (decimal)sampleTu.Value * sampleCusPerTu.Value;

        decimal? total = mode switch
        {
            RemarkMode.WholeUnitCount => totalCus,
            RemarkMode.PieceCount => totalCus is null || samplePiecesPerCu is null ? null : totalCus * samplePiecesPerCu,
            RemarkMode.DirectWeight => totalCus is null || sampleWeightPerCu is null ? null : totalCus * sampleWeightPerCu,
            _ => null
        };

        if (total is null or <= 0)
            return 0;

        return Math.Round(rawValue / total.Value * 100, 2);
    }
}
