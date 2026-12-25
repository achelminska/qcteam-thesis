using Microsoft.EntityFrameworkCore;
using QCteam.Modules.Catalog.Domain;
using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.ProductPhotos;

public class ProductPhotoService : IProductPhotoService
{
    // moje założenie (v2.7 tego nie określa): limit chroni dysk przed zalewaniem plikami
    public const int MaxPhotosPerProduct = 10;

    private readonly IAppDbContext _db;
    private readonly IFileStorage _storage;

    public ProductPhotoService(IAppDbContext db, IFileStorage storage)
    {
        _db = db;
        _storage = storage;
    }

    public async Task<Result<ProductPhotoResponse>> UploadAsync(Guid productId, ProductPhotoUpload upload)
    {
        if (!await _db.Set<Product>().AnyAsync(p => p.Id == productId))
            return Error.NotFound("product_not_found", "Product not found.");

        // filtr w AppDbContext ukrywa usunięte zdjęcia, więc limit liczy tylko aktualne
        var sortOrders = await _db.Set<ProductPhoto>()
            .Where(p => p.ProductId == productId)
            .Select(p => p.SortOrder)
            .ToListAsync();

        if (sortOrders.Count >= MaxPhotosPerProduct)
            return Error.Conflict("photo_limit_reached", $"A product can have at most {MaxPhotosPerProduct} photos.");

        var id = Guid.NewGuid();
        var saved = await ImageUploads.SaveAsync(_storage, $"products/{productId}", id, upload.Content);

        if (!saved.IsSuccess)
            return saved.Error!;

        var key = saved.Value!;

        var photo = new ProductPhoto
        {
            Id = id,
            ProductId = productId,
            FileKey = key,
            ThumbKey = key, // miniatura na razie = ten sam plik
            SortOrder = sortOrders.Count == 0 ? 0 : sortOrders.Max() + 1
        };

        _db.Set<ProductPhoto>().Add(photo);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch
        {
            // zapis do bazy się nie udał, więc nie zostawiamy osieroconego pliku
            await ImageUploads.DeleteAsync(_storage, key);
            throw;
        }

        return ToResponse(photo);
    }

    public async Task<Result<List<ProductPhotoResponse>>> ListAsync(Guid productId, CancellationToken ct)
    {
        if (!await _db.Set<Product>().AnyAsync(p => p.Id == productId, ct))
            return Error.NotFound("product_not_found", "Product not found.");

        var photos = await _db.Set<ProductPhoto>()
            .AsNoTracking()
            .Where(p => p.ProductId == productId)
            .OrderBy(p => p.SortOrder)
            .ThenBy(p => p.CreatedAt)
            .ToListAsync(ct);

        return photos.Select(ToResponse).ToList();
    }

    public async Task<Result<ProductPhotoFile>> GetFileAsync(Guid productId, Guid photoId, bool thumbnail, CancellationToken ct)
    {
        var photo = await _db.Set<ProductPhoto>()
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == photoId && p.ProductId == productId, ct);

        if (photo is null)
            return Error.NotFound("photo_not_found", "Photo not found.");

        var key = thumbnail ? photo.ThumbKey : photo.FileKey;
        var stream = await _storage.OpenReadAsync(key, ct);

        if (stream is null)
            return Error.NotFound("photo_file_missing", "The photo record exists, but the file is missing from storage.");

        return new ProductPhotoFile(stream, ImageFormat.ContentTypeFor(key));
    }

    public async Task<Result> DeleteAsync(Guid productId, Guid photoId)
    {
        var photo = await _db.Set<ProductPhoto>()
            .FirstOrDefaultAsync(p => p.Id == photoId && p.ProductId == productId);

        if (photo is null)
            return Error.NotFound("photo_not_found", "Photo not found.");

        // rekord usuwamy miękko (telefon dowie się o tym przy synchronizacji), a filtr go ukrywa;
        // sam plik, który zajmuje miejsce, usuwamy z magazynu od razu
        photo.SoftDelete(DateTime.UtcNow);

        await _db.SaveChangesAsync();

        await ImageUploads.DeleteAsync(_storage, photo.FileKey, photo.ThumbKey);

        return Result.Success();
    }

    private static ProductPhotoResponse ToResponse(ProductPhoto p)
    {
        var baseUrl = $"/api/products/{p.ProductId}/photos/{p.Id}";
        return new ProductPhotoResponse(p.Id, p.ProductId, p.SortOrder, $"{baseUrl}/file", $"{baseUrl}/thumbnail", p.CreatedAt);
    }
}
