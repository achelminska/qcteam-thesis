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

    public async Task<Result<ProductPhotoResponse>> UploadAsync(Guid productId, ProductPhotoUpload upload, CancellationToken ct)
    {
        if (!await _db.Set<Product>().AnyAsync(p => p.Id == productId, ct))
            return Error.NotFound("product_not_found", "Nie ma takiego produktu.");

        // filtr w AppDbContext ukrywa usunięte zdjęcia, więc limit liczy tylko aktualne
        var sortOrders = await _db.Set<ProductPhoto>()
            .Where(p => p.ProductId == productId)
            .Select(p => p.SortOrder)
            .ToListAsync(ct);

        if (sortOrders.Count >= MaxPhotosPerProduct)
            return Error.Conflict("photo_limit_reached", $"Produkt może mieć maksymalnie {MaxPhotosPerProduct} zdjęć.");

        // plik czytamy do pamięci (max 5 MB), żeby sprawdzić jego zawartość przed zapisem
        using var buffer = new MemoryStream();
        await upload.Content.CopyToAsync(buffer, ct);

        if (buffer.Length > ImageFormat.MaxBytes)
            return Error.Validation("file_too_large", "Zdjęcie może mieć maksymalnie 5 MB.");

        var header = buffer.GetBuffer().AsSpan(0, (int)Math.Min(buffer.Length, 16));
        var extension = ImageFormat.DetectExtension(header);

        if (extension is null)
            return Error.Validation("file_not_image", "Plik nie jest zdjęciem JPEG, PNG ani WebP.");

        // klucz budujemy sami (nie z nazwy pliku od klienta), więc nie da się podać ścieżki spoza magazynu
        var id = Guid.NewGuid();
        var key = $"products/{productId}/{id}{extension}";

        buffer.Position = 0;
        await _storage.SaveAsync(key, buffer, ct);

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
            await _db.SaveChangesAsync(ct);
        }
        catch
        {
            // zapis do bazy się nie udał, więc nie zostawiamy osieroconego pliku
            await _storage.DeleteAsync(key, CancellationToken.None);
            throw;
        }

        return ToResponse(photo);
    }

    public async Task<Result<List<ProductPhotoResponse>>> ListAsync(Guid productId, CancellationToken ct)
    {
        if (!await _db.Set<Product>().AnyAsync(p => p.Id == productId, ct))
            return Error.NotFound("product_not_found", "Nie ma takiego produktu.");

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
            return Error.NotFound("photo_not_found", "Nie ma takiego zdjęcia.");

        var key = thumbnail ? photo.ThumbKey : photo.FileKey;
        var stream = await _storage.OpenReadAsync(key, ct);

        if (stream is null)
            return Error.NotFound("photo_file_missing", "Rekord zdjęcia istnieje, ale pliku nie ma w magazynie.");

        return new ProductPhotoFile(stream, ImageFormat.ContentTypeFor(key));
    }

    public async Task<Result> DeleteAsync(Guid productId, Guid photoId, CancellationToken ct)
    {
        var photo = await _db.Set<ProductPhoto>()
            .FirstOrDefaultAsync(p => p.Id == photoId && p.ProductId == productId, ct);

        if (photo is null)
            return Error.NotFound("photo_not_found", "Nie ma takiego zdjęcia.");

        // rekord usuwamy miękko (telefon dowie się o tym przy synchronizacji), a filtr go ukrywa;
        // sam plik, który zajmuje miejsce, usuwamy z magazynu od razu
        photo.SoftDelete(DateTime.UtcNow);

        await _db.SaveChangesAsync(ct);

        try
        {
            await _storage.DeleteAsync(photo.FileKey, ct);

            if (photo.ThumbKey != photo.FileKey)
                await _storage.DeleteAsync(photo.ThumbKey, ct);
        }
        catch (IOException)
        {
            // rekord jest już oznaczony jako usunięty; zostały plik nie przeszkadza użytkownikowi
        }

        return Result.Success();
    }

    private static ProductPhotoResponse ToResponse(ProductPhoto p)
    {
        var baseUrl = $"/api/products/{p.ProductId}/photos/{p.Id}";
        return new ProductPhotoResponse(p.Id, p.ProductId, p.SortOrder, $"{baseUrl}/file", $"{baseUrl}/thumbnail", p.CreatedAt);
    }
}
