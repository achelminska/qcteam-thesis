using QCteam.SharedKernel;

namespace QCteam.Modules.Inspections.Domain;

// Jedna inspekcja produktu wykonana przez kontrolera.
public class Inspection : BaseEntity
{
    public Guid InspectionTypeId { get; set; }

    public Guid ProductId { get; set; }

    public Guid ControllerId { get; set; }

    public InspectionStatus Status { get; set; } = InspectionStatus.Draft;

    // puste, dopóki inspekcja nie jest zakończona
    public InspectionResult? Result { get; set; }

    public DateTime StartedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public string? PurchaseOrder { get; set; }

    public string? Comment { get; set; }

    // raport wzorcowy produktu (jeden na produkt); na razie nieobsługiwany
    public bool IsReference { get; set; }

    // wielkość próbki: domyślnie z produktu, kontroler może ją zmienić
    public int? SampleTu { get; set; }
    public int? SampleCusPerTu { get; set; }
    public int? SamplePiecesPerCu { get; set; }
    public decimal? SampleWeightPerCu { get; set; }

    // powód zakończenia wybrany z listy typu inspekcji
    public string? FinishReason { get; set; }

    // id pustych pól wymaganych w chwili zakończenia (jsonb), podstawa powiadomienia dla Head
    public List<Guid> MissingRequired { get; set; } = new();

    // formularz z dnia inspekcji (jsonb), żeby stary raport nie zmieniał się po edycji szablonu
    public string TemplateSnapshot { get; set; } = "{}";
}
