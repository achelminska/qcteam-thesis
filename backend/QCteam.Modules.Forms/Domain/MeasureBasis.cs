using System.Text.Json.Serialization;

namespace QCteam.Modules.Forms.Domain;

// Co mierzy pole Number: sztukę (Piece) albo opakowanie konsumenckie (Cu). W API i w bazie zapisywane jako tekst.
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum MeasureBasis
{
    Piece,
    Cu
}
