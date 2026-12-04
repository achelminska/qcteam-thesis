using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Domain;

// Zdjęcie wzorcowe produktu. Plik leży w magazynie, a w bazie jest tylko jego klucz.
// ThumbKey to miniatura do list (na razie wskazuje ten sam plik co FileKey).
// Usuwanie: rekord miękko (DeletedAt, żeby telefon dowiedział się o tym przy synchronizacji), a plik z magazynu fizycznie.
public class ProductPhoto : BaseEntity
{
    public Guid ProductId { get; set; }

    public string FileKey { get; set; } = "";
    public string ThumbKey { get; set; } = "";

    public int SortOrder { get; set; }
}
