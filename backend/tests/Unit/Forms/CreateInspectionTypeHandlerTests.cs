using QCteam.Modules.Forms.Domain;
using QCteam.Modules.Forms.Features.InspectionTypes;
using QCteam.Modules.Forms.Features.InspectionTypes.CreateInspectionType;
using QCteam.SharedKernel;

namespace Tests.Unit;

public class CreateInspectionTypeHandlerTests
{
    private static InspectionTypeRequest ValidRequest() => new(
        Name: "Standard",
        Description: null,
        Color: "#1D9E75",
        SortOrder: 0,
        AutoAccept: false,
        AllowedByDefault: true,
        HasSummaryStep: true,
        ReasonMode: ReasonMode.None,
        Reasons: null);

    private static async Task<(Result<InspectionTypeResponse> Result, FakeInspectionTypeService Fake)> Run(InspectionTypeRequest request)
    {
        var fake = new FakeInspectionTypeService();
        var result = await new CreateInspectionTypeHandler(fake).HandleAsync(request);
        return (result, fake);
    }

    [Fact]
    public async Task HandleAsync_ValidRequest_ReturnsSuccess()
    {
        var (result, fake) = await Run(ValidRequest());

        Assert.True(result.IsSuccess);
        Assert.True(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_RequiredModeWithReasons_ReturnsSuccess()
    {
        var (result, _) = await Run(ValidRequest() with { ReasonMode = ReasonMode.Required, Reasons = ["Supplier recall", "Rejected"] });

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task HandleAsync_EmptyName_ReturnsNameRequired()
    {
        var (result, fake) = await Run(ValidRequest() with { Name = "  " });

        Assert.False(result.IsSuccess);
        Assert.Equal("name_required", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_TooLongName_ReturnsNameTooLong()
    {
        var (result, _) = await Run(ValidRequest() with { Name = new string('A', 201) });

        Assert.Equal("name_too_long", result.Error!.Code);
    }

    [Theory]
    [InlineData("red")]
    [InlineData("#12345")]
    [InlineData("#GGGGGG")]
    public async Task HandleAsync_BadColor_ReturnsColorInvalid(string color)
    {
        var (result, _) = await Run(ValidRequest() with { Color = color });

        Assert.Equal("color_invalid", result.Error!.Code);
    }

    [Fact]
    public async Task HandleAsync_NegativeSortOrder_ReturnsSortOrderInvalid()
    {
        var (result, _) = await Run(ValidRequest() with { SortOrder = -1 });

        Assert.Equal("sort_order_invalid", result.Error!.Code);
    }

    [Fact]
    public async Task HandleAsync_ReasonsWithModeNone_ReturnsReasonsNotAllowed()
    {
        var (result, _) = await Run(ValidRequest() with { Reasons = ["Rejected"] });

        Assert.Equal("reasons_not_allowed", result.Error!.Code);
    }

    [Fact]
    public async Task HandleAsync_OptionalModeWithoutReasons_ReturnsReasonsRequired()
    {
        var (result, _) = await Run(ValidRequest() with { ReasonMode = ReasonMode.Optional });

        Assert.Equal("reasons_required", result.Error!.Code);
    }

    [Fact]
    public async Task HandleAsync_DuplicateReasons_ReturnsReasonDuplicate()
    {
        var (result, _) = await Run(ValidRequest() with { ReasonMode = ReasonMode.Optional, Reasons = ["Rejected", " rejected "] });

        Assert.Equal("reason_duplicate", result.Error!.Code);
    }
}
