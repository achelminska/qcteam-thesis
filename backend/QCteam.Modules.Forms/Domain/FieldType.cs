using System.Text.Json.Serialization;

namespace QCteam.Modules.Forms.Domain;

// Rodzaj pola formularza. W API i w bazie zapisywane jako tekst.
// Number = liczba (pomiar), List = wybór ze słownika, Scale = skala 1..Max.
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum FieldType
{
    Text,
    Number,
    List,
    Date,
    Scale
}
