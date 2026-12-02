using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Domain;

// Pozycja słownika. Dezaktywowana pozycja znika z listy wyboru, ale zostaje w raportach.
public class DictionaryItem : BaseEntity
{
    public Guid DictionaryId { get; set; }

    public string Value { get; set; } = "";

    // kolejność wyświetlania
    public int SortOrder { get; set; }
}
