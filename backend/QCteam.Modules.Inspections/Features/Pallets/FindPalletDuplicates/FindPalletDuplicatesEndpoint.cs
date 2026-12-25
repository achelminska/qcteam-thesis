using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Inspections.Features.Pallets.FindPalletDuplicates;

[Route("api/inspections/pallet-duplicates")]
public class FindPalletDuplicatesEndpoint : ApiControllerBase
{
    private readonly FindPalletDuplicatesHandler _handler;

    public FindPalletDuplicatesEndpoint(FindPalletDuplicatesHandler handler) => _handler = handler;

    // Ostrzeżenie o duplikacie palety na żywo, zanim kontroler zapisze szkic.
    [HttpGet]
    public async Task<ActionResult<List<PalletDuplicate>>> Find([FromQuery] string[] numbers, [FromQuery] Guid? exceptInspectionId, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(numbers, exceptInspectionId, ct));
}
