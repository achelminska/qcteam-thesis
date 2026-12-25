using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Domain;

// Typ inspekcji (np. standardowa) z ustawieniami, które dotyczą każdej inspekcji tego typu.
public class InspectionType : BaseEntity
{
    public string Name { get; set; } = "";

    public string? Description { get; set; }

    // kolor w formacie #RRGGBB
    public string? Color { get; set; }

    // kolejność wyświetlania
    public int SortOrder { get; set; }

    // czy inspekcja tego typu jest przyjmowana automatycznie
    public bool AutoAccept { get; set; }

    // czy typ jest dozwolony dla kategorii i produktów, które nie mają własnych reguł (InspectionTypePolicies)
    public bool AllowedByDefault { get; set; }

    // czy po wypełnieniu formularza jest jeszcze krok podsumowania
    public bool HasSummaryStep { get; set; } = true;

    public ReasonMode ReasonMode { get; set; } = ReasonMode.None;

    // lista powodów zakończenia do wyboru (jsonb); pusta, gdy ReasonMode = None
    public List<string> Reasons { get; set; } = new();
}
