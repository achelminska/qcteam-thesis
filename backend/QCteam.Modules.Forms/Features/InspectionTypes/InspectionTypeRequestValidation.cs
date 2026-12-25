using System.Text.RegularExpressions;
using QCteam.Modules.Forms.Domain;
using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.InspectionTypes;

// Proste sprawdzenia formatu żądania, wspólne dla Create i Update.
// Zwraca pierwszy znaleziony błąd albo null, gdy żądanie jest poprawne.
internal static partial class InspectionTypeRequestValidation
{
    private const int MaxReasons = 50;

    [GeneratedRegex("^#[0-9A-Fa-f]{6}$")]
    private static partial Regex ColorFormat();

    public static Error? Check(InspectionTypeRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Error.Validation("name_required", "Inspection type name is required.");

        if (request.Name.Length > 200)
            return Error.Validation("name_too_long", "Name can be at most 200 characters long.");

        if (request.Description is { Length: > 1000 })
            return Error.Validation("description_too_long", "Description can be at most 1000 characters long.");

        if (!string.IsNullOrWhiteSpace(request.Color) && !ColorFormat().IsMatch(request.Color))
            return Error.Validation("color_invalid", "Color must be in the #RRGGBB format.");

        if (request.SortOrder < 0)
            return Error.Validation("sort_order_invalid", "Sort order cannot be negative.");

        if (!Enum.IsDefined(request.ReasonMode))
            return Error.Validation("reason_mode_invalid", "Unknown reason mode.");

        var reasons = request.Reasons ?? new List<string>();

        if (reasons.Any(string.IsNullOrWhiteSpace))
            return Error.Validation("reason_empty", "A reason cannot be empty.");

        if (reasons.Any(r => r.Trim().Length > 200))
            return Error.Validation("reason_too_long", "A reason can be at most 200 characters long.");

        if (reasons.Count > MaxReasons)
            return Error.Validation("too_many_reasons", $"There can be at most {MaxReasons} reasons.");

        if (reasons.Select(r => r.Trim().ToLowerInvariant()).Distinct().Count() != reasons.Count)
            return Error.Validation("reason_duplicate", "Reasons must be unique.");

        // powody mają sens tylko wtedy, gdy kontroler może albo musi któryś wybrać
        if (request.ReasonMode == ReasonMode.None && reasons.Count > 0)
            return Error.Validation("reasons_not_allowed", "Reasons can only be set when the reason mode is Optional or Required.");

        if (request.ReasonMode != ReasonMode.None && reasons.Count == 0)
            return Error.Validation("reasons_required", "Add at least one reason or set the reason mode to None.");

        return null;
    }
}
