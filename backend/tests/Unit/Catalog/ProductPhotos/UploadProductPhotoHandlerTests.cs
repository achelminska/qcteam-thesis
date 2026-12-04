using QCteam.Modules.Catalog.Features.ProductPhotos;
using QCteam.Modules.Catalog.Features.ProductPhotos.UploadProductPhoto;

namespace Tests.Unit;

public class UploadProductPhotoHandlerTests
{
    private static ProductPhotoUpload ValidUpload() => new(new MemoryStream([1, 2, 3]), "image/jpeg", 3);

    [Fact]
    public async Task HandleAsync_ValidJpeg_ReturnsSuccess()
    {
        var fake = new FakeProductPhotoService();
        var handler = new UploadProductPhotoHandler(fake);

        var result = await handler.HandleAsync(Guid.NewGuid(), ValidUpload(), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(fake.UploadCalled);
    }

    [Fact]
    public async Task HandleAsync_ContentTypeInDifferentCase_ReturnsSuccess()
    {
        var fake = new FakeProductPhotoService();
        var handler = new UploadProductPhotoHandler(fake);

        var result = await handler.HandleAsync(Guid.NewGuid(), ValidUpload() with { ContentType = "IMAGE/PNG" }, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(fake.UploadCalled);
    }

    [Fact]
    public async Task HandleAsync_EmptyFile_ReturnsFileRequired()
    {
        var fake = new FakeProductPhotoService();
        var handler = new UploadProductPhotoHandler(fake);

        var result = await handler.HandleAsync(Guid.NewGuid(), ValidUpload() with { Length = 0 }, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("file_required", result.Error!.Code);
        Assert.False(fake.UploadCalled);
    }

    [Fact]
    public async Task HandleAsync_FileOverFiveMegabytes_ReturnsFileTooLarge()
    {
        var fake = new FakeProductPhotoService();
        var handler = new UploadProductPhotoHandler(fake);

        var result = await handler.HandleAsync(Guid.NewGuid(), ValidUpload() with { Length = ImageFormat.MaxBytes + 1 }, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("file_too_large", result.Error!.Code);
        Assert.False(fake.UploadCalled);
    }

    [Fact]
    public async Task HandleAsync_FileOfExactlyFiveMegabytes_ReturnsSuccess()
    {
        var fake = new FakeProductPhotoService();
        var handler = new UploadProductPhotoHandler(fake);

        var result = await handler.HandleAsync(Guid.NewGuid(), ValidUpload() with { Length = ImageFormat.MaxBytes }, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(fake.UploadCalled);
    }

    [Theory]
    [InlineData("application/pdf")]
    [InlineData("image/gif")]
    [InlineData("text/html")]
    [InlineData("")]
    public async Task HandleAsync_DisallowedContentType_ReturnsFileTypeNotAllowed(string contentType)
    {
        var fake = new FakeProductPhotoService();
        var handler = new UploadProductPhotoHandler(fake);

        var result = await handler.HandleAsync(Guid.NewGuid(), ValidUpload() with { ContentType = contentType }, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("file_type_not_allowed", result.Error!.Code);
        Assert.False(fake.UploadCalled);
    }
}
