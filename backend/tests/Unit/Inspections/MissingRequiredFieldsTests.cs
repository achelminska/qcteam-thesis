using QCteam.Modules.Forms.Domain;
using QCteam.Modules.Forms.Features.EffectiveForms;
using QCteam.Modules.Forms.Features.FormFields;
using QCteam.Modules.Forms.Features.FormTemplates;
using QCteam.Modules.Inspections.Features.Inspections;

namespace Tests.Unit;

public class MissingRequiredFieldsTests
{
    private static FormFieldResponse Field(FieldType type, bool required) => new(
        Id: Guid.NewGuid(), ModuleId: Guid.NewGuid(), Type: type, Label: "Field", HelperText: null, Required: required,
        SortOrder: 0, MeasurementCount: 1, MeasureBasis: null, Min: null, Max: null, DefectBelowId: null,
        DefectAboveId: null, DefectMismatchId: null, SpecificationId: null, SpecName: null, DictionaryId: null,
        AllowPhotos: false, Key: null, IsActive: true, CreatedAt: DateTime.UtcNow, UpdatedAt: DateTime.UtcNow);

    private static EffectiveFormResponse Form(params FormFieldResponse[] fields) => new(
        Guid.NewGuid(), [Guid.NewGuid()],
        [new FormTemplateModuleResponse(Guid.NewGuid(), "Module", 0, fields.ToList(), [])], []);

    [Fact]
    public void RequiredFieldWithoutAnswer_IsMissing()
    {
        var field = Field(FieldType.Text, true);

        var missing = MissingRequiredFields.Find(Form(field), new HashSet<Guid>());

        Assert.Equal(new List<Guid> { field.Id }, missing);
    }

    [Fact]
    public void AnsweredOrOptionalFields_AreNotMissing()
    {
        var answered = Field(FieldType.Text, true);
        var optional = Field(FieldType.Text, false);

        var missing = MissingRequiredFields.Find(Form(answered, optional), new HashSet<Guid> { answered.Id });

        Assert.Empty(missing);
    }

    [Fact]
    public void ProductInfoPhotosAndPallets_AreNeverMissing()
    {
        var form = Form(Field(FieldType.ProductInfo, true), Field(FieldType.Photos, true), Field(FieldType.Pallet, true));

        Assert.Empty(MissingRequiredFields.Find(form, new HashSet<Guid>()));
    }
}
