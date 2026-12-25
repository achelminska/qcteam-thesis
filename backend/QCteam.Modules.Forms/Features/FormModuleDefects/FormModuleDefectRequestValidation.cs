using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.FormModuleDefects;

// Proste sprawdzenia formatu żądania, wspólne dla Create i Update.
internal static class FormModuleDefectRequestValidation
{
    public static Error? Check(FormModuleDefectRequest request)
    {
        if (request.DefectTypeId == Guid.Empty)
            return Error.Validation("defect_type_required", "Defect type is required.");

        if (request.SortOrder < 0)
            return Error.Validation("sort_order_invalid", "Sort order cannot be negative.");

        return null;
    }
}
