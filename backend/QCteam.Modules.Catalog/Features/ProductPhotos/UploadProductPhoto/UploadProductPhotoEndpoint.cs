using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.ProductPhotos.UploadProductPhoto;

[Route("api/products/{productId:guid}/photos")]
public class UploadProductPhotoEndpoint : ApiControllerBase
{
    private readonly UploadProductPhotoHandler _handler;

    public UploadProductPhotoEndpoint(UploadProductPhotoHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpPost]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(ProductPhotoResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<ProductPhotoResponse>> Upload(Guid productId, [FromForm] UploadProductPhotoForm form, CancellationToken ct)
    {
        var file = form.File;
        await using var stream = file.OpenReadStream();

        var result = await _handler.HandleAsync(productId, new ProductPhotoUpload(stream, file.ContentType, file.Length), ct);

        if (!result.IsSuccess)
            return Problem(result.Error!);

        return Created(result.Value!.FileUrl, result.Value);
    }
}
