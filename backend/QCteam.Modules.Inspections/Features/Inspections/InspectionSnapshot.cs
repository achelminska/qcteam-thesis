using System.Text.Json;
using QCteam.Modules.Forms.Features.EffectiveForms;

namespace QCteam.Modules.Inspections.Features.Inspections;

// Migawka formularza z dnia inspekcji w jednej kolumnie jsonb.
public static class InspectionSnapshot
{
    public static string Serialize(EffectiveFormResponse form) => JsonSerializer.Serialize(form);

    public static EffectiveFormResponse Deserialize(string json) =>
        JsonSerializer.Deserialize<EffectiveFormResponse>(json)
        ?? throw new InvalidOperationException("Inspection snapshot is empty.");
}
