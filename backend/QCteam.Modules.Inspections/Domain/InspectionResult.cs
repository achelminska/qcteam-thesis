using System.Text.Json.Serialization;

namespace QCteam.Modules.Inspections.Domain;

// Wynik zakończonej inspekcji. W API i w bazie zapisywany jako tekst.
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum InspectionResult
{
    Accepted,
    Rejected
}
