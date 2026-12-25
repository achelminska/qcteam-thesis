using QCteam.Modules.Forms.Domain;
using QCteam.Modules.Forms.Features.EffectiveForms;
using QCteam.Modules.Forms.Features.FormFields;
using QCteam.Modules.Forms.Features.FormTemplates;
using QCteam.Modules.Inspections.Features.Inspections;

namespace Tests.Unit;

public class AutoRemarksTests
{
    private static readonly Guid Below = Guid.NewGuid();
    private static readonly Guid Above = Guid.NewGuid();
    private static readonly Guid Mismatch = Guid.NewGuid();

    private static FormFieldResponse Field(decimal? min, decimal? max, Guid? below, Guid? above, Guid? mismatch, FieldType type = FieldType.Number) => new(
        Id: Guid.NewGuid(), ModuleId: Guid.NewGuid(), Type: type, Label: "Temperature", HelperText: null, Required: false,
        SortOrder: 0, MeasurementCount: 3, MeasureBasis: null, Min: min, Max: max, DefectBelowId: below,
        DefectAboveId: above, DefectMismatchId: mismatch, SpecificationId: null, SpecName: null, DictionaryId: null,
        AllowPhotos: false, Key: null, IsActive: true, CreatedAt: DateTime.UtcNow, UpdatedAt: DateTime.UtcNow);

    private static EffectiveFormResponse Form(params FormFieldResponse[] fields) => new(
        Guid.NewGuid(), [Guid.NewGuid()],
        [new FormTemplateModuleResponse(Guid.NewGuid(), "Module", 0, fields.ToList(), [])], []);

    private static Dictionary<Guid, List<decimal>> Values(FormFieldResponse field, params decimal[] values) =>
        new() { [field.Id] = values.ToList() };

    [Fact]
    public void AverageAboveMax_AddsAboveDefect()
    {
        var field = Field(1, 6, Below, Above, null);

        var result = AutoRemarks.Find(Form(field), Values(field, 7));

        Assert.Equal([new AutoRemark(Above, field.Id)], result);
    }

    [Fact]
    public void AverageBelowMin_AddsBelowDefect()
    {
        var field = Field(1, 6, Below, Above, null);

        var result = AutoRemarks.Find(Form(field), Values(field, 0));

        Assert.Equal([new AutoRemark(Below, field.Id)], result);
    }

    [Fact]
    public void AverageInRange_AddsNothing()
    {
        var field = Field(1, 6, Below, Above, Mismatch);

        // pojedynczy pomiar poza normą nie wystarcza, liczy się średnia serii
        Assert.Empty(AutoRemarks.Find(Form(field), Values(field, 0, 6, 6)));
    }

    [Fact]
    public void MismatchDefect_ReplacesMissingDirectionalDefect()
    {
        var field = Field(1, 6, null, null, Mismatch);

        var result = AutoRemarks.Find(Form(field), Values(field, 10));

        Assert.Equal([new AutoRemark(Mismatch, field.Id)], result);
    }

    [Fact]
    public void NoDefectConfigured_AddsNothing()
    {
        var field = Field(1, 6, null, null, null);

        Assert.Empty(AutoRemarks.Find(Form(field), Values(field, 10)));
    }

    [Fact]
    public void OneSidedLimit_IsChecked()
    {
        var field = Field(null, 6, Below, Above, null);

        Assert.Equal([new AutoRemark(Above, field.Id)], AutoRemarks.Find(Form(field), Values(field, 7)));
        Assert.Empty(AutoRemarks.Find(Form(field), Values(field, -50)));
    }

    [Fact]
    public void NoLimitsOrNoMeasurements_AddsNothing()
    {
        var withoutLimits = Field(null, null, Below, Above, Mismatch);
        var withLimits = Field(1, 6, Below, Above, Mismatch);

        Assert.Empty(AutoRemarks.Find(Form(withoutLimits), Values(withoutLimits, 100)));
        Assert.Empty(AutoRemarks.Find(Form(withLimits), new Dictionary<Guid, List<decimal>>()));
    }

    [Fact]
    public void NonNumberField_IsIgnored()
    {
        var field = Field(1, 6, Below, Above, Mismatch, FieldType.Text);

        Assert.Empty(AutoRemarks.Find(Form(field), Values(field, 100)));
    }
}
