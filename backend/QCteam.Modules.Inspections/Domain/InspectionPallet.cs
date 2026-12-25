using QCteam.SharedKernel;

namespace QCteam.Modules.Inspections.Domain;

// Numer palety z inspekcji; służy do nieblokującego ostrzeżenia o duplikacie.
public class InspectionPallet : BaseEntity
{
    public Guid InspectionId { get; set; }

    // zapisany wielkimi literami (PalletNumbers.Normalize), żeby "abc1" i "ABC1" były tą samą paletą
    public string PalletNumber { get; set; } = "";
}
