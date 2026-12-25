using QCteam.Modules.Inspections.Domain;
using QCteam.SharedKernel;

namespace QCteam.Modules.Inspections.Features.Inspections;

// Kto i kiedy może zmieniać inspekcję; wspólne dla zapisu szkicu, zdjęć i reszty akcji.
internal static class InspectionAccess
{
    public static bool CanManage(Inspection inspection, Guid userId, bool isHead) =>
        isHead || inspection.ControllerId == userId;

    // Edytować, kończyć i anulować można tylko własny szkic (Head każdy).
    public static Error? CheckEditable(Inspection? inspection, Guid userId, bool isHead)
    {
        if (inspection is null)
            return Error.NotFound("inspection_not_found", "Inspection not found.");

        if (!CanManage(inspection, userId, isHead))
            return Error.Forbidden("inspection_forbidden", "Only the controller who made the inspection or a Head can do that.");

        if (inspection.Status != InspectionStatus.Draft)
            return Error.Conflict("inspection_not_draft", "Only a draft inspection can be changed.");

        return null;
    }
}
