using QCteam.SharedKernel;

namespace Tests.Unit;

public class ImageUploadsTests
{
    private class MemoryStorage : IFileStorage
    {
        public Dictionary<string, byte[]> Files { get; } = new();

        public async Task SaveAsync(string key, Stream content, CancellationToken ct)
        {
            using var copy = new MemoryStream();
            await content.CopyToAsync(copy, ct);
            Files[key] = copy.ToArray();
        }

        public Task<Stream?> OpenReadAsync(string key, CancellationToken ct) =>
            Task.FromResult<Stream?>(Files.TryGetValue(key, out var bytes) ? new MemoryStream(bytes) : null);

        public Task DeleteAsync(string key, CancellationToken ct)
        {
            Files.Remove(key);
            return Task.CompletedTask;
        }
    }

    private static readonly byte[] Jpeg = [0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10, 0x4A, 0x46, 0x49, 0x46];

    [Fact]
    public void Check_EmptyFile_ReturnsFileRequired() =>
        Assert.Equal("file_required", ImageUploads.Check(0, "image/jpeg")?.Code);

    [Fact]
    public void Check_TooLargeFile_ReturnsFileTooLarge() =>
        Assert.Equal("file_too_large", ImageUploads.Check(ImageFormat.MaxBytes + 1, "image/jpeg")?.Code);

    [Fact]
    public void Check_WrongContentType_ReturnsNotAllowed() =>
        Assert.Equal("file_type_not_allowed", ImageUploads.Check(10, "application/pdf")?.Code);

    [Fact]
    public void Check_ValidJpeg_ReturnsNull() => Assert.Null(ImageUploads.Check(10, "IMAGE/JPEG"));

    [Fact]
    public async Task SaveAsync_Jpeg_StoresFileUnderBuiltKey()
    {
        var storage = new MemoryStorage();
        var id = Guid.NewGuid();

        var result = await ImageUploads.SaveAsync(storage, "inspections/abc", id, new MemoryStream(Jpeg));

        Assert.True(result.IsSuccess);
        Assert.Equal($"inspections/abc/{id}.jpg", result.Value);
        Assert.True(storage.Files.ContainsKey(result.Value!));
    }

    [Fact]
    public async Task SaveAsync_NotAnImage_ReturnsErrorAndStoresNothing()
    {
        var storage = new MemoryStorage();

        var result = await ImageUploads.SaveAsync(storage, "inspections/abc", Guid.NewGuid(), new MemoryStream([1, 2, 3, 4]));

        Assert.Equal("file_not_image", result.Error?.Code);
        Assert.Empty(storage.Files);
    }

    [Fact]
    public async Task DeleteAsync_RemovesEachFileOnce()
    {
        var storage = new MemoryStorage();
        storage.Files["a.jpg"] = Jpeg;

        await ImageUploads.DeleteAsync(storage, "a.jpg", "a.jpg");

        Assert.Empty(storage.Files);
    }
}
