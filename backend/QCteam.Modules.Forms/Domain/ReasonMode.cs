using System.Text.Json.Serialization;

namespace QCteam.Modules.Forms.Domain;

// Czy kontroler musi podać powód zakończenia inspekcji: nie (None), może (Optional) albo musi (Required).
// W API i w bazie zapisywane jako tekst.
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ReasonMode
{
    None,
    Optional,
    Required
}
