using QCteam.Modules.Forms.Domain;
using QCteam.Modules.Forms.Features.FormFields;
using QCteam.Modules.Forms.Features.FormFields.CreateFormField;
using QCteam.SharedKernel;

namespace Tests.Unit;

public class CreateFormFieldHandlerTests
{
    // Pole z samymi wartościami domyślnymi; każdy test podaje tylko to, co dla niego ważne.
    private static FormFieldRequest Field(
        FieldType type = FieldType.Text,
        string label = "Field",
        bool required = false,
        int measurementCount = 1,
        MeasureBasis? measureBasis = null,
        decimal? min = null,
        decimal? max = null,
        Guid? defectBelowId = null,
        Guid? defectAboveId = null,
        Guid? defectMismatchId = null,
        Guid? specificationId = null,
        string? specName = null,
        Guid? dictionaryId = null,
        bool allowPhotos = false,
        string? key = null) => new(
            type, label, null, required, 0, measurementCount, measureBasis, min, max,
            defectBelowId, defectAboveId, defectMismatchId, specificationId, specName, dictionaryId, allowPhotos, key);

    // poprawne pole Number; kolejne testy zmieniają w nim jedną rzecz
    private static FormFieldRequest NumberField() =>
        Field(FieldType.Number, "Brix", required: true, measurementCount: 3, measureBasis: MeasureBasis.Piece, min: 8m, max: 14m, specName: "Brix");

    private static async Task<(Result<FormFieldResponse> Result, FakeFormFieldService Fake)> Run(FormFieldRequest request)
    {
        var fake = new FakeFormFieldService();
        var result = await new CreateFormFieldHandler(fake).HandleAsync(Guid.NewGuid(), request);
        return (result, fake);
    }

    private static async Task AssertErrorAsync(FormFieldRequest request, string code)
    {
        var (result, fake) = await Run(request);

        Assert.False(result.IsSuccess);
        Assert.Equal(code, result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_ValidNumberField_ReturnsSuccess()
    {
        var (result, fake) = await Run(NumberField());

        Assert.True(result.IsSuccess);
        Assert.True(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_NumberFieldWithThresholdDefects_ReturnsSuccess()
    {
        var (result, _) = await Run(NumberField() with { DefectBelowId = Guid.NewGuid(), DefectAboveId = Guid.NewGuid() });

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task HandleAsync_ListFieldWithMismatchDefect_ReturnsSuccess()
    {
        var (result, _) = await Run(Field(FieldType.List, dictionaryId: Guid.NewGuid(), defectMismatchId: Guid.NewGuid(), key: "colour"));

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task HandleAsync_ValidScaleField_ReturnsSuccess()
    {
        var (result, _) = await Run(Field(FieldType.Scale, max: 5m));

        Assert.True(result.IsSuccess);
    }

    [Theory]
    [InlineData(FieldType.ProductInfo)]
    [InlineData(FieldType.Escalate)]
    [InlineData(FieldType.Supplier)]
    [InlineData(FieldType.Variety)]
    [InlineData(FieldType.DateCode)]
    [InlineData(FieldType.SampleSize)]
    [InlineData(FieldType.Pallet)]
    [InlineData(FieldType.Photos)]
    public async Task HandleAsync_SystemBlock_ReturnsSuccess(FieldType type)
    {
        var (result, fake) = await Run(Field(type));

        Assert.True(result.IsSuccess);
        Assert.True(fake.CreateCalled);
    }

    [Fact]
    public Task HandleAsync_SystemBlockWithPhotos_ReturnsError()
        => AssertErrorAsync(Field(FieldType.Supplier, allowPhotos: true), "system_field_photos_not_allowed");

    [Fact]
    public Task HandleAsync_RequiredProductInfo_ReturnsError()
        => AssertErrorAsync(Field(FieldType.ProductInfo, required: true), "product_info_not_required");

    [Fact]
    public Task HandleAsync_SystemBlockWithLimits_ReturnsLimitsNotAllowed()
        => AssertErrorAsync(Field(FieldType.SampleSize, min: 1m, max: 5m), "limits_not_allowed");

    [Fact]
    public Task HandleAsync_EmptyLabel_ReturnsLabelRequired()
        => AssertErrorAsync(NumberField() with { Label = "  " }, "label_required");

    [Fact]
    public Task HandleAsync_TooLongKey_ReturnsKeyTooLong()
        => AssertErrorAsync(NumberField() with { Key = new string('k', 101) }, "key_too_long");

    [Fact]
    public Task HandleAsync_MinGreaterThanMax_ReturnsLimitsInvalid()
        => AssertErrorAsync(NumberField() with { Min = 20m, Max = 10m }, "limits_invalid");

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public Task HandleAsync_MeasurementCountOutOfRange_ReturnsError(int count)
        => AssertErrorAsync(NumberField() with { MeasurementCount = count }, "measurement_count_invalid");

    [Fact]
    public Task HandleAsync_TextFieldWithManyMeasurements_ReturnsError()
        => AssertErrorAsync(Field(FieldType.Text, measurementCount: 2), "measurement_count_number_only");

    [Fact]
    public Task HandleAsync_MeasureBasisOnNonNumber_ReturnsError()
        => AssertErrorAsync(Field(FieldType.Date, measureBasis: MeasureBasis.Cu), "measure_basis_number_only");

    [Fact]
    public Task HandleAsync_SpecificationByIdAndByName_ReturnsConflict()
        => AssertErrorAsync(NumberField() with { SpecificationId = Guid.NewGuid() }, "specification_conflict");

    [Fact]
    public Task HandleAsync_SpecificationOnTextField_ReturnsError()
        => AssertErrorAsync(Field(FieldType.Text, specName: "Brix"), "specification_number_only");

    [Fact]
    public Task HandleAsync_ListWithoutDictionary_ReturnsDictionaryRequired()
        => AssertErrorAsync(Field(FieldType.List), "dictionary_required");

    [Fact]
    public Task HandleAsync_DictionaryOnNumberField_ReturnsDictionaryListOnly()
        => AssertErrorAsync(NumberField() with { DictionaryId = Guid.NewGuid() }, "dictionary_list_only");

    [Theory]
    [InlineData(1)]
    [InlineData(11)]
    [InlineData(5.5)]
    public Task HandleAsync_ScaleMaxOutOfRange_ReturnsError(double max)
        => AssertErrorAsync(Field(FieldType.Scale, max: (decimal)max), "scale_max_invalid");

    [Fact]
    public Task HandleAsync_ScaleWithMin_ReturnsScaleMinNotAllowed()
        => AssertErrorAsync(Field(FieldType.Scale, min: 1m, max: 5m), "scale_min_not_allowed");

    [Fact]
    public Task HandleAsync_LimitsOnTextField_ReturnsLimitsNotAllowed()
        => AssertErrorAsync(Field(FieldType.Text, min: 1m), "limits_not_allowed");

    [Fact]
    public Task HandleAsync_ThresholdDefectOnTextField_ReturnsError()
        => AssertErrorAsync(Field(FieldType.Text, defectBelowId: Guid.NewGuid()), "defect_thresholds_number_only");

    [Fact]
    public Task HandleAsync_ThresholdDefectOnListField_ReturnsError()
        => AssertErrorAsync(Field(FieldType.List, dictionaryId: Guid.NewGuid(), defectAboveId: Guid.NewGuid()), "defect_thresholds_number_only");

    [Fact]
    public Task HandleAsync_MismatchDefectOnNumberField_ReturnsError()
        => AssertErrorAsync(NumberField() with { DefectMismatchId = Guid.NewGuid() }, "defect_mismatch_list_only");
}
