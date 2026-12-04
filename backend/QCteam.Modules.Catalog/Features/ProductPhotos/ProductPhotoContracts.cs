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

// Plik do pobrania (strumień + typ), nie jest zwracany jako JSON.
public record ProductPhotoFile(Stream Content, string ContentType);
