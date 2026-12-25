using Microsoft.EntityFrameworkCore;
using QCteam.Modules.Forms.Domain;
using QCteam.Modules.Inspections.Domain;
using QCteam.Modules.Inspections.Features.Inspections;
using QCteam.SharedKernel;

namespace QCteam.Modules.Inspections.Features.Photos;

public class InspectionPhotoService : IInspectionPhotoService
{
    // moje założenie (v2.7 tego nie określa): limit chroni dysk przed zalewaniem plikami
    public const int MaxPhotosPerInspection = 30;

    private readonly IAppDbContext _db;
    private readonly IFileStorage _storage;

    public InspectionPhotoService(IAppDbContext db, IFileStorage storage)
    {
        _db = db;
        _storage = storage;
    }

    public async Task<Result<InspectionPhotoResponse>> UploadAsync(Guid inspectionId, Guid userId, bool isHead, Guid fieldId, InspectionPhotoUpload upload)
    {
        var inspection = await _db.Set<Inspection>().AsNoTracking().FirstOrDefaultAsync(i => i.Id == inspectionId);

        var error = InspectionAccess.CheckEditable(inspection, userId, isHead);
        if (error is not null)
            return error;

        var field = InspectionSnapshot.Deserialize(inspection!.TemplateSnapshot)
            .Modules.SelectMany(m => m.Fields)
            .FirstOrDefault(f => f.Id == fieldId);

        if (field is null)
            return Error.Validation("photo_field_unknown", "The photo refers to a field that is not in this inspection's form.");

        // zdjęcia przyjmuje blok Photos albo pole z włączonym AllowPhotos
        if (field.Type != FieldType.Photos && !field.AllowPhotos)
            return Error.Validation("photo_field_not_allowed", "This field does not accept photos.");

        // filtr w AppDbContext ukrywa usunięte zdjęcia, więc limit liczy tylko aktualne
        if (await _db.Set<InspectionPhoto>().CountAsync(p => p.InspectionId == inspectionId) >= MaxPhotosPerInspection)
            return Error.Conflict("photo_limit_reached", $"An inspection can have at most {MaxPhotosPerInspection} photos.");

        var id = Guid.CreateVersion7();
        var saved = await ImageUploads.SaveAsync(_storage, $"inspections/{inspectionId}", id, upload.Content);

        if (!saved.IsSuccess)
            return saved.Error!;

        var key = saved.Value!;

        var photo = new InspectionPhoto
        {
            Id = id,
            InspectionId = inspectionId,
            FieldId = fieldId,
            FileKey = key,
            ThumbKey = key, // miniatura na razie = ten sam plik
            TakenAt = DateTime.UtcNow
        };

        _db.Set<InspectionPhoto>().Add(photo);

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

    public async Task<Result<InspectionPhotoFile>> GetFileAsync(Guid inspectionId, Guid photoId, bool thumbnail, CancellationToken ct)
    {
        // zdjęcia usuniętej inspekcji są ukryte razem z nią
        if (!await _db.Set<Inspection>().AnyAsync(i => i.Id == inspectionId, ct))
            return Error.NotFound("inspection_not_found", "Inspection not found.");

        var photo = await _db.Set<InspectionPhoto>()
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == photoId && p.InspectionId == inspectionId, ct);

        if (photo is null)
            return Error.NotFound("photo_not_found", "Photo not found.");

        var key = thumbnail ? photo.ThumbKey : photo.FileKey;
        var stream = await _storage.OpenReadAsync(key, ct);

        if (stream is null)
            return Error.NotFound("photo_file_missing", "The photo record exists, but the file is missing from storage.");

        return new InspectionPhotoFile(stream, ImageFormat.ContentTypeFor(key));
    }

    public async Task<Result> DeleteAsync(Guid inspectionId, Guid photoId, Guid userId, bool isHead)
    {
        var inspection = await _db.Set<Inspection>().AsNoTracking().FirstOrDefaultAsync(i => i.Id == inspectionId);

        var error = InspectionAccess.CheckEditable(inspection, userId, isHead);
        if (error is not null)
            return error;

        var photo = await _db.Set<InspectionPhoto>().FirstOrDefaultAsync(p => p.Id == photoId && p.InspectionId == inspectionId);

        if (photo is null)
            return Error.NotFound("photo_not_found", "Photo not found.");

        // rekord usuwamy miękko, a plik, który zajmuje miejsce, od razu z magazynu
        photo.SoftDelete(DateTime.UtcNow);

        await _db.SaveChangesAsync();

        await ImageUploads.DeleteAsync(_storage, photo.FileKey, photo.ThumbKey);

        return Result.Success();
    }

    public static InspectionPhotoResponse ToResponse(InspectionPhoto p)
    {
        var baseUrl = $"/api/inspections/{p.InspectionId}/photos/{p.Id}";
        return new InspectionPhotoResponse(p.Id, p.InspectionId, p.FieldId, $"{baseUrl}/file", $"{baseUrl}/thumbnail", p.TakenAt);
    }
}
