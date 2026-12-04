using QCteam.Modules.Catalog.Features.DefectTypes;
using QCteam.Modules.Catalog.Features.DefectTypes.UpdateDefectType;

namespace Tests.Unit;

public class UpdateDefectTypeHandlerTests
{
    private static DefectTypeRequest ValidRequest() => new(
        ParentId: null,
        Name: "Gnicie",
        Tolerance: 2m,
        CategoryId: null,
        ProductId: null);

    [Fact]
    public async Task HandleAsync_ValidRequest_ReturnsSuccess()
    {
        var fake = new FakeDefectTypeService();
        var handler = new UpdateDefectTypeHandler(fake);

        var result = await handler.HandleAsync(Guid.NewGuid(), ValidRequest(), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("Gnicie", result.Value!.Name);
        Assert.True(fake.UpdateCalled);
    }

    [Fact]
    public async Task HandleAsync_EmptyName_ReturnsNameRequired()
    {
        var fake = new FakeDefectTypeService();
        var handler = new UpdateDefectTypeHandler(fake);

        var result = await handler.HandleAsync(Guid.NewGuid(), ValidRequest() with { Name = "" }, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("name_required", result.Error!.Code);
        Assert.False(fake.UpdateCalled);
    }
}
