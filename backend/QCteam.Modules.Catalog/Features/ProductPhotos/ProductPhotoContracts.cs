using Microsoft.AspNetCore.Http;

namespace QCteam.Modules.Catalog.Features.ProductPhotos;

// Wysyłany plik: strumień, deklarowany typ i długość (nazwy pliku od klienta celowo nie używamy).
public record ProductPhotoUpload(Stream Content, string ContentType, long Length);

public record ProductPhotoResponse(
    Guid Id,
    Guid ProductId,
    int SortOrder,
    string FileUrl,
    string ThumbnailUrl,
    DateTime CreatedAt);

// Formularz uploadu (multipart/form-data). Plik jest właściwością klasy, bo Swashbuckle
// poprawnie opisuje w Swaggerze tylko taki wariant, gdy akcja ma też parametr z trasy.
public class UploadProductPhotoForm
{
    public IFormFile File { get; set; } = null!;
}

// Plik do pobrania (strumień + typ), nie jest zwracany jako JSON.
public record ProductPhotoFile(Stream Content, string ContentType);
