using QCteam.SharedKernel;

namespace QCteam.Modules.Inspections.Domain;

// Zgłoszona usterka: rodzaj usterki i wartość, ręcznie albo automatycznie po przekroczeniu progu.
public class InspectionRemark : BaseEntity
{
    public Guid InspectionId { get; set; }

    public Guid DefectTypeId { get; set; }

    // pole albo grupa usterek z migawki, z którego pochodzi uwaga (nie jest kluczem obcym)
    public Guid? FieldId { get; set; }

    public RemarkMode Mode { get; set; }

    public decimal RawValue { get; set; }

    public bool IsAuto { get; set; }
}
