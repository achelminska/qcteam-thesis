using QCteam.Modules.Catalog.Features.ProductPhotos;

namespace Tests.Unit;

public class ImageFormatTests
{
    [Fact]
    public void DetectExtension_JpegHeader_ReturnsJpg()
    {
        byte[] header = [0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10, 0x4A, 0x46, 0x49, 0x46];

        Assert.Equal(".jpg", ImageFormat.DetectExtension(header));
    }

    [Fact]
    public void DetectExtension_PngHeader_ReturnsPng()
    {
        byte[] header = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00, 0x00];

        Assert.Equal(".png", ImageFormat.DetectExtension(header));
    }

    [Fact]
    public void DetectExtension_WebpHeader_ReturnsWebp()
    {
        // "RIFF" + rozmiar + "WEBP"
        byte[] header = [0x52, 0x49, 0x46, 0x46, 0x24, 0x00, 0x00, 0x00, 0x57, 0x45, 0x42, 0x50];

        Assert.Equal(".webp", ImageFormat.DetectExtension(header));
    }

    [Fact]
    public void DetectExtension_RiffWithoutWebp_ReturnsNull()
    {
        // inny plik RIFF (np. WAV) nie jest zdjęciem
        byte[] header = [0x52, 0x49, 0x46, 0x46, 0x24, 0x00, 0x00, 0x00, 0x57, 0x41, 0x56, 0x45];

        Assert.Null(ImageFormat.DetectExtension(header));
    }

    [Fact]
    public void DetectExtension_PlainText_ReturnsNull()
    {
        byte[] header = "<html><script>"u8.ToArray();

        Assert.Null(ImageFormat.DetectExtension(header));
    }

    [Fact]
    public void DetectExtension_TooShort_ReturnsNull()
    {
        Assert.Null(ImageFormat.DetectExtension([0xFF, 0xD8]));
        Assert.Null(ImageFormat.DetectExtension([]));
    }

    [Theory]
    [InlineData("products/a/b.jpg", "image/jpeg")]
    [InlineData("products/a/b.PNG", "image/png")]
    [InlineData("products/a/b.webp", "image/webp")]
    [InlineData("products/a/b.bin", "application/octet-stream")]
    public void ContentTypeFor_Extension_ReturnsMatchingType(string key, string expected)
    {
        Assert.Equal(expected, ImageFormat.ContentTypeFor(key));
    }
}
