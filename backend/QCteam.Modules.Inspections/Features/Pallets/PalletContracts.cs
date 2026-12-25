using QCteam.Modules.Inspections.Domain;

namespace QCteam.Modules.Inspections.Features.Pallets;

// Ta sama paleta była już w innej inspekcji (ostrzeżenie, nie błąd).
public record PalletDuplicate(
    string PalletNumber,
    Guid InspectionId,
    string ProductName,
    string InspectionTypeName,
    InspectionStatus Status,
    DateTime StartedAt);
