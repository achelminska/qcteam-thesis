using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Domain;

public class FormField : BaseEntity
{
    public Guid ModuleId { get; set; }

    public FieldType Type { get; set; }

    public string Label { get; set; } = "";

    public string? HelperText { get; set; }

    public bool Required { get; set; }

    public int SortOrder { get; set; }

    // ile pomiarów robi kontroler (tylko Number może mieć więcej niż 1)
    public int MeasurementCount { get; set; } = 1;

    // tylko Number
    public MeasureBasis? MeasureBasis { get; set; }

    // Number: dolna i górna granica; Scale: Min puste, Max to górna wartość skali (1..Max)
    public decimal? Min { get; set; }
    public decimal? Max { get; set; }

    // tylko Number: istniejąca norma wybrana z listy albo nazwa istniejącej normy
    // (szablon globalny nie zna produktu, więc norma jest znajdowana po nazwie podczas inspekcji)
    public Guid? SpecificationId { get; set; }
    public string? SpecName { get; set; }

    // tylko List
    public Guid? DictionaryId { get; set; }

    public bool AllowPhotos { get; set; }
}
