using System.Text.Json.Serialization;

namespace QCteam.Modules.Inspections.Domain;

// Sposób, w jaki kontroler podał wielkość usterki; od niego zależy, jak liczy się procent.
// PieceCount: sztuki, DirectWeight: waga usterki, WholeUnitCount: całe opakowania (CU), Presence: sama obecność.
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum RemarkMode
{
    PieceCount,
    DirectWeight,
    WholeUnitCount,
    Presence
}
