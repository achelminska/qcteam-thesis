using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.ProductPhotos.DeleteProductPhoto;

[Route("api/products/{productId:guid}/photos")]
public class DeleteProductPhotoEndpoint : ApiControllerBase
{
    private readonly DeleteProductPhotoHandler _handler;

    public DeleteProductPhotoEndpoint(DeleteProductPhotoHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpDelete("{photoId:guid}")]
    public async Task<IActionResult> Delete(Guid productId, Guid photoId, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(productId, photoId, ct));
}
