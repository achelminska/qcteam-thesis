using QCteam.SharedKernel;

namespace QCteam.Modules.Inspections.Features.Pallets.FindPalletDuplicates;

public class FindPalletDuplicatesHandler
{
    private readonly IPalletService _service;

    public FindPalletDuplicatesHandler(IPalletService service) => _service = service;

    public async Task<Result<List<PalletDuplicate>>> HandleAsync(IEnumerable<string>? numbers, Guid? exceptInspectionId, CancellationToken ct)
    {
        var error = PalletNumbers.Check(numbers);
        if (error is not null)
            return error;

        return await _service.FindDuplicatesAsync(PalletNumbers.Normalize(numbers), exceptInspectionId, ct);
    }
}
