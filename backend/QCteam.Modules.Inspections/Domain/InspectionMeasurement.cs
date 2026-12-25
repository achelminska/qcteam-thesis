using QCteam.SharedKernel;

namespace QCteam.Modules.Inspections.Domain;

// Pojedynczy pomiar z serii dla odpowiedzi; ze średniej serii liczy się porównanie z normą.
public class InspectionMeasurement : BaseEntity
{
    public Guid AnswerId { get; set; }

    public int SeriesIndex { get; set; }

    public decimal Value { get; set; }
}
