using QCteam.Modules.Catalog.Features.DefectTypes;
using QCteam.Modules.Catalog.Features.DefectTypes.CreateDefectType;

namespace Tests.Unit;

public class CreateDefectTypeHandlerTests
{
    private static DefectTypeRequest ValidRequest() => new(
        ParentId: null,
        Name: "Uszkodzenia mechaniczne",
        Tolerance: 5m,
        CategoryId: null,
        ProductId: null);

    [Fact]
    public async Task HandleAsync_ValidRequest_ReturnsSuccess()
    {
        var fake = new FakeDefectTypeService();
        var handler = new CreateDefectTypeHandler(fake);

        var result = await handler.HandleAsync(ValidRequest());

        Assert.True(result.IsSuccess);
        Assert.Equal("Uszkodzenia mechaniczne", result.Value!.Name);
        Assert.True(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_AssignedToCategoryOnly_ReturnsSuccess()
    {
        var fake = new FakeDefectTypeService();
        var handler = new CreateDefectTypeHandler(fake);

        var result = await handler.HandleAsync(ValidRequest() with { CategoryId = Guid.NewGuid() });

        Assert.True(result.IsSuccess);
        Assert.True(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_EmptyName_ReturnsNameRequired()
    {
        var fake = new FakeDefectTypeService();
        var handler = new CreateDefectTypeHandler(fake);

        var result = await handler.HandleAsync(ValidRequest() with { Name = "  " });

        Assert.False(result.IsSuccess);
        Assert.Equal("name_required", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_TooLongName_ReturnsNameTooLong()
    {
        var fake = new FakeDefectTypeService();
        var handler = new CreateDefectTypeHandler(fake);

        var result = await handler.HandleAsync(ValidRequest() with { Name = new string('A', 201) });

        Assert.False(result.IsSuccess);
        Assert.Equal("name_too_long", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_NegativeTolerance_ReturnsToleranceInvalid()
    {
        var fake = new FakeDefectTypeService();
        var handler = new CreateDefectTypeHandler(fake);

        var result = await handler.HandleAsync(ValidRequest() with { Tolerance = -1m });

        Assert.False(result.IsSuccess);
        Assert.Equal("tolerance_invalid", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_BothCategoryAndProduct_ReturnsScopeConflict()
    {
        var fake = new FakeDefectTypeService();
        var handler = new CreateDefectTypeHandler(fake);
        var request = ValidRequest() with { CategoryId = Guid.NewGuid(), ProductId = Guid.NewGuid() };

        var result = await handler.HandleAsync(request);

        Assert.False(result.IsSuccess);
        Assert.Equal("defect_scope_conflict", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }
}
