using QCteam.SharedKernel;

namespace QCteam.Modules.Inspections.Features.Pallets;

public interface IPalletService
{
    // Inne inspekcje z którąkolwiek z podanych palet; exceptInspectionId pomija inspekcję, którą kontroler właśnie wypełnia.
    Task<Result<List<PalletDuplicate>>> FindDuplicatesAsync(IReadOnlyCollection<string> numbers, Guid? exceptInspectionId, CancellationToken ct);
}
