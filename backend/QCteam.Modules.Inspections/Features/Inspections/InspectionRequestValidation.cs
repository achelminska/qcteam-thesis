using QCteam.Modules.Inspections.Features.Pallets;
using QCteam.SharedKernel;

namespace QCteam.Modules.Inspections.Features.Inspections;

// Proste sprawdzenia formatu żądań; to, co wymaga bazy (pola z migawki, usterki), sprawdza serwis.
internal static class InspectionRequestValidation
{
    public static Error? Check(CreateInspectionRequest request)
    {
        if (request.PurchaseOrder is { Length: > 100 })
            return Error.Validation("purchase_order_too_long", "Purchase order can be at most 100 characters long.");

        return null;
    }

    public static Error? Check(SaveInspectionRequest request)
    {
        if (request.PurchaseOrder is { Length: > 100 })
            return Error.Validation("purchase_order_too_long", "Purchase order can be at most 100 characters long.");

        if (request.Comment is { Length: > 2000 })
            return Error.Validation("comment_too_long", "Comment can be at most 2000 characters long.");

        if (request.SampleTu <= 0 || request.SampleCusPerTu <= 0 || request.SamplePiecesPerCu <= 0 || request.SampleWeightPerCu <= 0)
            return Error.Validation("sample_invalid", "Sample values must be greater than zero.");

        var answers = request.Answers ?? [];

        if (answers.Select(a => a.FieldId).Distinct().Count() != answers.Count)
            return Error.Validation("answer_duplicated", "Each field can have only one answer.");

        foreach (var answer in answers)
        {
            if (answer.ValueText is { Length: > 2000 })
                return Error.Validation("answer_too_long", "An answer can be at most 2000 characters long.");

            var measurements = answer.Measurements ?? [];

            if (measurements.Any(m => m.SeriesIndex < 0))
                return Error.Validation("measurement_index_invalid", "Measurement index cannot be negative.");

            if (measurements.Select(m => m.SeriesIndex).Distinct().Count() != measurements.Count)
                return Error.Validation("measurement_duplicated", "Each measurement index can be used only once per field.");
        }

        foreach (var remark in request.Remarks ?? [])
        {
            if (!Enum.IsDefined(remark.Mode))
                return Error.Validation("remark_mode_invalid", "Unknown remark mode.");

            if (remark.RawValue < 0)
                return Error.Validation("remark_value_invalid", "Remark value cannot be negative.");
        }

        return PalletNumbers.Check(request.Pallets);
    }

    public static Error? Check(CompleteInspectionRequest request)
    {
        if (request.Result is not null && !Enum.IsDefined(request.Result.Value))
            return Error.Validation("result_invalid", "Unknown inspection result.");

        if (request.FinishReason is { Length: > 200 })
            return Error.Validation("finish_reason_too_long", "Finish reason can be at most 200 characters long.");

        return null;
    }
}
