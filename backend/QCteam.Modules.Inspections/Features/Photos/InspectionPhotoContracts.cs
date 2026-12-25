using Microsoft.AspNetCore.Http;

namespace QCteam.Modules.Inspections.Features.Photos;

// Wysyłany plik: strumień, deklarowany typ i długość (nazwy pliku od klienta celowo nie używamy).
public record InspectionPhotoUpload(Stream Content, string ContentType, long Length);

public record InspectionPhotoResponse(
    Guid Id,
    Guid InspectionId,
    Guid FieldId,
    string FileUrl,
    string ThumbnailUrl,
    DateTime TakenAt);

// Formularz uploadu (multipart/form-data): plik i pole formularza, do którego zdjęcie należy.
public class UploadInspectionPhotoForm
{
    public IFormFile File { get; set; } = null!;

    public Guid FieldId { get; set; }
}

// Plik do pobrania (strumień + typ), nie jest zwracany jako JSON.
public record InspectionPhotoFile(Stream Content, string ContentType);
