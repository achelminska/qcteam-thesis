using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Domain;

public class Category : BaseEntity
{
    public string Name { get; set; } = "";

    // kategoria nadrzędna; null = kategoria główna (maks. dwa poziomy, reguła jest w CategoryService)
    public Guid? ParentId { get; set; }

    // kolejność wyświetlania
    public int SortOrder { get; set; }
}
