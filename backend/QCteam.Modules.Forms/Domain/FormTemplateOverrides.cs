using System.Text.Json;
using System.Text.Json.Serialization;

namespace QCteam.Modules.Forms.Domain;

// Zmiany warstwy względem warstw wyżej (kolumna Overrides, jsonb). Warstwa zapisuje tylko różnice.
public class FormTemplateOverrides
{
    // Id ukrytych elementów: modułów, pól i grup usterek
    public List<Guid> Hidden { get; set; } = new();

    // Id pola, modułu albo grupy usterek -> zmienione wartości
    public Dictionary<Guid, FieldOverride> Fields { get; set; } = new();

    // nadpisane tolerancje usterek
    public List<ToleranceOverride> Tolerances { get; set; } = new();
}

// Wartości, które warstwa zmienia; null = bez zmiany. Dla modułu i grupy usterek ma sens tylko SortOrder.
public class FieldOverride
{
    public bool? Required { get; set; }
    public bool? AllowPhotos { get; set; }
    public int? SortOrder { get; set; }
    public Guid? SpecificationId { get; set; }
    public string? SpecName { get; set; }
    public Guid? DefectBelowId { get; set; }
    public Guid? DefectAboveId { get; set; }
    public Guid? DefectMismatchId { get; set; }
}

public class ToleranceOverride
{
    public Guid DefectTypeId { get; set; }
    public decimal Tolerance { get; set; }
}

// Zapis i odczyt kolumny jsonb: jedno miejsce dla konwertera EF i porównywania zmian.
public static class FormTemplateOverridesJson
{
    private static readonly JsonSerializerOptions Options = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public static string Serialize(FormTemplateOverrides overrides) => JsonSerializer.Serialize(overrides, Options);

    public static FormTemplateOverrides Deserialize(string json) =>
        JsonSerializer.Deserialize<FormTemplateOverrides>(json, Options) ?? new FormTemplateOverrides();
}
