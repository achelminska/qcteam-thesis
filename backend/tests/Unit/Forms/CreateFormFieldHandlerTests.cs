using QCteam.Modules.Forms.Domain;
using QCteam.Modules.Forms.Features.FormFields;
using QCteam.Modules.Forms.Features.FormFields.CreateFormField;
using QCteam.SharedKernel;

namespace Tests.Unit;

public class CreateFormFieldHandlerTests
{
    // poprawne pole Number; kolejne testy zmieniają w nim jedną rzecz
    private static FormFieldRequest NumberField() => new(
        Type: FieldType.Number,
        Label: "Brix",
        HelperText: null,
        Required: true,
        SortOrder: 0,
        MeasurementCount: 3,
        MeasureBasis: MeasureBasis.Piece,
        Min: 8m,
        Max: 14m,
        SpecificationId: null,
        SpecName: "Brix",
        DictionaryId: null,
        AllowPhotos: false);

    private static async Task<(Result<FormFieldResponse> Result, FakeFormFieldService Fake)> Run(FormFieldRequest request)
    {
        var fake = new FakeFormFieldService();
        var result = await new CreateFormFieldHandler(fake).HandleAsync(Guid.NewGuid(), request);
        return (result, fake);
    }

    private static void AssertError(Result<FormFieldResponse> result, FakeFormFieldService fake, string code)
    {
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
    public async Task HandleAsync_ValidListField_ReturnsSuccess()
    {
        var request = new FormFieldRequest(FieldType.List, "Colour", null, false, 1, 1, null, null, null, null, null, Guid.NewGuid(), true);

        var (result, _) = await Run(request);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task HandleAsync_ValidScaleField_ReturnsSuccess()
    {
        var request = new FormFieldRequest(FieldType.Scale, "Firmness", null, false, 2, 1, null, null, 5m, null, null, null, false);

        var (result, _) = await Run(request);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task HandleAsync_EmptyLabel_ReturnsLabelRequired()
    {
        var (result, fake) = await Run(NumberField() with { Label = "  " });

        AssertError(result, fake, "label_required");
    }

    [Fact]
    public async Task HandleAsync_MinGreaterThanMax_ReturnsLimitsInvalid()
    {
        var (result, fake) = await Run(NumberField() with { Min = 20m, Max = 10m });

        AssertError(result, fake, "limits_invalid");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public async Task HandleAsync_MeasurementCountOutOfRange_ReturnsError(int count)
    {
        var (result, fake) = await Run(NumberField() with { MeasurementCount = count });

        AssertError(result, fake, "measurement_count_invalid");
    }

    [Fact]
    public async Task HandleAsync_TextFieldWithManyMeasurements_ReturnsError()
    {
        var request = NumberField() with { Type = FieldType.Text, MeasureBasis = null, Min = null, Max = null, SpecName = null, MeasurementCount = 2 };

        var (result, fake) = await Run(request);

        AssertError(result, fake, "measurement_count_number_only");
    }

    [Fact]
    public async Task HandleAsync_MeasureBasisOnNonNumber_ReturnsError()
    {
        var request = new FormFieldRequest(FieldType.Date, "Packed on", null, false, 0, 1, MeasureBasis.Cu, null, null, null, null, null, false);

        var (result, fake) = await Run(request);

        AssertError(result, fake, "measure_basis_number_only");
    }

    [Fact]
    public async Task HandleAsync_SpecificationByIdAndByName_ReturnsConflict()
    {
        var (result, fake) = await Run(NumberField() with { SpecificationId = Guid.NewGuid() });

        AssertError(result, fake, "specification_conflict");
    }

    [Fact]
    public async Task HandleAsync_SpecificationOnTextField_ReturnsError()
    {
        var request = new FormFieldRequest(FieldType.Text, "Note", null, false, 0, 1, null, null, null, null, "Brix", null, false);

        var (result, fake) = await Run(request);

        AssertError(result, fake, "specification_number_only");
    }

    [Fact]
    public async Task HandleAsync_ListWithoutDictionary_ReturnsDictionaryRequired()
    {
        var request = new FormFieldRequest(FieldType.List, "Colour", null, false, 0, 1, null, null, null, null, null, null, false);

        var (result, fake) = await Run(request);

        AssertError(result, fake, "dictionary_required");
    }

    [Fact]
    public async Task HandleAsync_DictionaryOnNumberField_ReturnsDictionaryListOnly()
    {
        var (result, fake) = await Run(NumberField() with { DictionaryId = Guid.NewGuid() });

        AssertError(result, fake, "dictionary_list_only");
    }

    [Theory]
    [InlineData(1, "scale_max_invalid")]
    [InlineData(11, "scale_max_invalid")]
    [InlineData(5.5, "scale_max_invalid")]
    public async Task HandleAsync_ScaleMaxOutOfRange_ReturnsError(double max, string code)
    {
        var request = new FormFieldRequest(FieldType.Scale, "Firmness", null, false, 0, 1, null, null, (decimal)max, null, null, null, false);

        var (result, fake) = await Run(request);

        AssertError(result, fake, code);
    }

    [Fact]
    public async Task HandleAsync_ScaleWithMin_ReturnsScaleMinNotAllowed()
    {
        var request = new FormFieldRequest(FieldType.Scale, "Firmness", null, false, 0, 1, null, 1m, 5m, null, null, null, false);

        var (result, fake) = await Run(request);

        AssertError(result, fake, "scale_min_not_allowed");
    }

    [Fact]
    public async Task HandleAsync_LimitsOnTextField_ReturnsLimitsNotAllowed()
    {
        var request = new FormFieldRequest(FieldType.Text, "Note", null, false, 0, 1, null, 1m, null, null, null, null, false);

        var (result, fake) = await Run(request);

        AssertError(result, fake, "limits_not_allowed");
    }
}
