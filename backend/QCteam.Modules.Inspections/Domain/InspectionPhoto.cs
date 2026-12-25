using QCteam.SharedKernel;

namespace QCteam.Modules.Inspections.Domain;

// Zdjęcie zrobione podczas inspekcji. W bazie tylko klucze plików, same pliki leżą w magazynie (IFileStorage).
public class InspectionPhoto : BaseEntity
{
    public Guid InspectionId { get; set; }

    // opcjonalne powiązanie z usterką; uwagi są zapisywane od nowa przy każdym zapisie szkicu, więc API go na razie nie ustawia
    public Guid? RemarkId { get; set; }

    // pole z migawki formularza (blok Photos albo pole z AllowPhotos), nie jest kluczem obcym
    public Guid FieldId { get; set; }

    public string FileKey { get; set; } = "";

    public string ThumbKey { get; set; } = "";

    public DateTime TakenAt { get; set; }
}
