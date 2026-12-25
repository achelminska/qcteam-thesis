using System.Text.Json.Serialization;

namespace QCteam.Modules.Forms.Domain;

// Rodzaj pola formularza. W API i w bazie zapisywane jako tekst.
// Pola zwykłe: Text, Number (pomiar), List (wybór ze słownika), Date, Scale (skala 1..Max).
// Bloki systemowe: aplikacja sama je wyświetla i zapisuje, a Head tylko dodaje je do modułu:
// ProductInfo (nagłówek produktu, bez odpowiedzi), Escalate (pytanie do Heada), Supplier, Variety,
// DateCode (data z opakowania), SampleSize (wielkość próbki), Pallet (numery palet), Photos (nazwany blok zdjęć).
// Kraj pochodzenia to zwykłe pole List ze słownikiem "Countries", więc osobnego bloku nie ma.
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum FieldType
{
    Text,
    Number,
    List,
    Date,
    Scale,
    ProductInfo,
    Escalate,
    Supplier,
    Variety,
    DateCode,
    SampleSize,
    Pallet,
    Photos
}

public static class FieldTypeExtensions
{
    // Blok systemowy: nie ma własnych granic, normy, słownika ani zdjęć przy polu.
    public static bool IsSystem(this FieldType type) => type is
        FieldType.ProductInfo or FieldType.Escalate or FieldType.Supplier or FieldType.Variety or
        FieldType.DateCode or FieldType.SampleSize or FieldType.Pallet or FieldType.Photos;

    // Blok, który może wystąpić w szablonie tylko raz (Photos może być kilka, każdy z własną nazwą).
    public static bool IsSingleton(this FieldType type) => type.IsSystem() && type != FieldType.Photos;
}
