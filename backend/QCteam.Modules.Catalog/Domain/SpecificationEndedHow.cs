using System.Text.Json.Serialization;

namespace QCteam.Modules.Catalog.Domain;

// Dlaczego tymczasowa norma przestała obowiązywać. W API i w bazie zapisywane jako tekst.
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum SpecificationEndedHow
{
    // minął termin ExpiresAt
    Expired,

    // Head dodał nową tymczasową normę dla tego samego celu
    Replaced,

    // Head zakończył normę ręcznie przed terminem
    Cleared
}
