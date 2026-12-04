using QCteam.Modules.Catalog.Features.Categories;
using QCteam.Modules.Catalog.Features.Categories.UpdateCategory;

namespace Tests.Unit;

public class UpdateCategoryHandlerTests
{
    [Fact]
    public async Task HandleAsync_ValidRequest_ReturnsSuccess()
    {
        var fake = new FakeCategoryService();
        var handler = new UpdateCategoryHandler(fake);
        var request = new CategoryRequest("Warzywa", null, 2);

        var result = await handler.HandleAsync(Guid.NewGuid(), request, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("Warzywa", result.Value!.Name);
        Assert.True(fake.UpdateCalled);
    }

    [Fact]
    public async Task HandleAsync_EmptyName_ReturnsNameRequired()
    {
        var fake = new FakeCategoryService();
        var handler = new UpdateCategoryHandler(fake);
        var request = new CategoryRequest("", null, 0);

        var result = await handler.HandleAsync(Guid.NewGuid(), request, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("name_required", result.Error!.Code);
        Assert.False(fake.UpdateCalled);
    }

    [Fact]
    public async Task HandleAsync_TooLongName_ReturnsNameTooLong()
    {
        var fake = new FakeCategoryService();
        var handler = new UpdateCategoryHandler(fake);
        var request = new CategoryRequest(new string('A', 201), null, 0);

        var result = await handler.HandleAsync(Guid.NewGuid(), request, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("name_too_long", result.Error!.Code);
        Assert.False(fake.UpdateCalled);
    }
}
