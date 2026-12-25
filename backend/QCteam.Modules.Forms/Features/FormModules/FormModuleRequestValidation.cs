using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.FormModules;

// Proste sprawdzenia formatu żądania, wspólne dla Create i Update.
internal static class FormModuleRequestValidation
{
    public static Error? Check(FormModuleRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Error.Validation("name_required", "Module name is required.");

        if (request.Name.Length > 200)
            return Error.Validation("name_too_long", "Name can be at most 200 characters long.");

        if (request.SortOrder < 0)
            return Error.Validation("sort_order_invalid", "Sort order cannot be negative.");

        return null;
    }
}
