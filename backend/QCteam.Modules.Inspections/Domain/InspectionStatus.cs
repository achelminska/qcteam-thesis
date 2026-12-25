using System.Text.Json.Serialization;

namespace QCteam.Modules.Inspections.Domain;

// Szkic jest edytowalny, zakończona i anulowana inspekcja już nie. W API i w bazie zapisywane jako tekst.
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum InspectionStatus
{
    Draft,
    Completed,
    Cancelled
}
