using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.DefectTypes.UpdateDefectType;

[Route("api/defect-types")]
public class UpdateDefectTypeEndpoint : ApiControllerBase
{
    private readonly UpdateDefectTypeHandler _handler;

    public UpdateDefectTypeEndpoint(UpdateDefectTypeHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<DefectTypeResponse>> Update(Guid id, DefectTypeRequest request, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(id, request, ct));
}
