using System.Text.Json.Serialization;

namespace QCteam.Modules.Catalog.Domain;

// Do czego odnosi się norma: sztuka, opakowanie konsumenckie (CU) albo karton/skrzynka (TU).
// W API i w bazie zapisywane jako tekst ("Piece", "Cu", "Tu").
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum SpecificationBasis
{
    Piece,
    Cu,
    Tu
}
