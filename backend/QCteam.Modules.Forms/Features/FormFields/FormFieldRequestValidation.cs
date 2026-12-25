using QCteam.Modules.Forms.Domain;
using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.FormFields;

// Sprawdzenia formatu żądania wspólne dla Create i Update. To samo pilnuje CHECK w bazie.
// Zwraca pierwszy znaleziony błąd albo null, gdy żądanie jest poprawne.
internal static class FormFieldRequestValidation
{
    public static Error? Check(FormFieldRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Label))
            return Error.Validation("label_required", "Field label is required.");

        if (request.Label.Length > 200)
            return Error.Validation("label_too_long", "Label can be at most 200 characters long.");

        if (request.HelperText is { Length: > 500 })
            return Error.Validation("helper_text_too_long", "Helper text can be at most 500 characters long.");

        if (!Enum.IsDefined(request.Type))
            return Error.Validation("field_type_invalid", "Unknown field type.");

        if (request.SortOrder < 0)
            return Error.Validation("sort_order_invalid", "Sort order cannot be negative.");

        if (request.MeasurementCount is < 1 or > 100)
            return Error.Validation("measurement_count_invalid", "The number of measurements must be between 1 and 100.");

        // blok systemowy ma tylko etykietę, kolejność i wymagalność; zdjęcia to osobny blok Photos
        if (request.Type.IsSystem() && request.AllowPhotos)
            return Error.Validation("system_field_photos_not_allowed", "A system block cannot have photos; add a Photos block instead.");

        // ProductInfo to nagłówek bez odpowiedzi, więc nie ma czego wymagać
        if (request.Type == FieldType.ProductInfo && request.Required)
            return Error.Validation("product_info_not_required", "The product info block has no answer, so it cannot be required.");

        var isNumber = request.Type == FieldType.Number;

        if (!isNumber && request.MeasurementCount != 1)
            return Error.Validation("measurement_count_number_only", "Only a Number field can have more than one measurement.");

        if (request.MeasureBasis is not null)
        {
            if (!Enum.IsDefined(request.MeasureBasis.Value))
                return Error.Validation("measure_basis_invalid", "Unknown measure basis.");

            if (!isNumber)
                return Error.Validation("measure_basis_number_only", "Only a Number field can have a measure basis.");
        }

        if (request.Key is { Length: > 100 })
            return Error.Validation("key_too_long", "Key can be at most 100 characters long.");

        // progi usterek ma tylko pole Number (poniżej min i powyżej max), niezgodność z normą tylko pole List
        if (!isNumber && (request.DefectBelowId is not null || request.DefectAboveId is not null))
            return Error.Validation("defect_thresholds_number_only", "Only a Number field can have defects for values below the minimum or above the maximum.");

        if (request.Type != FieldType.List && request.DefectMismatchId is not null)
            return Error.Validation("defect_mismatch_list_only", "Only a List field can have a defect for a value that does not match the norm.");

        var hasSpecName = !string.IsNullOrWhiteSpace(request.SpecName);

        if (request.SpecificationId is not null && hasSpecName)
            return Error.Validation("specification_conflict", "Point to a specification either by id or by name, not both.");

        if (!isNumber && (request.SpecificationId is not null || hasSpecName))
            return Error.Validation("specification_number_only", "Only a Number field can point to a specification.");

        if (request.SpecName is { Length: > 200 })
            return Error.Validation("spec_name_too_long", "Specification name can be at most 200 characters long.");

        if (request.Type == FieldType.List && request.DictionaryId is null)
            return Error.Validation("dictionary_required", "A List field needs a dictionary.");

        if (request.Type != FieldType.List && request.DictionaryId is not null)
            return Error.Validation("dictionary_list_only", "Only a List field can have a dictionary.");

        return CheckLimits(request);
    }

    private static Error? CheckLimits(FormFieldRequest request)
    {
        switch (request.Type)
        {
            case FieldType.Number:
                if (request.Min is not null && request.Max is not null && request.Min > request.Max)
                    return Error.Validation("limits_invalid", "Min cannot be greater than Max.");
                return null;

            case FieldType.Scale:
                // skala to 1..Max, więc dolnej granicy nie ma
                if (request.Min is not null)
                    return Error.Validation("scale_min_not_allowed", "A Scale field has no minimum; it always starts at 1.");
                if (request.Max is null || request.Max < 2 || request.Max > 10 || request.Max != decimal.Truncate(request.Max.Value))
                    return Error.Validation("scale_max_invalid", "The top of a scale must be a whole number between 2 and 10.");
                return null;

            default:
                if (request.Min is not null || request.Max is not null)
                    return Error.Validation("limits_not_allowed", "Only Number and Scale fields can have limits.");
                return null;
        }
    }
}
