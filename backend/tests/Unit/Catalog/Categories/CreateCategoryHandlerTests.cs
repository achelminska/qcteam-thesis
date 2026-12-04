using QCteam.Modules.Catalog.Features.Categories;
using QCteam.Modules.Catalog.Features.Categories.CreateCategory;

namespace Tests.Unit;

public class CreateCategoryHandlerTests
{
    [Fact]
    public async Task HandleAsync_ValidRequest_ReturnsSuccess()
    {
        var fake = new FakeCategoryService();
        var handler = new CreateCategoryHandler(fake);
        var request = new CategoryRequest("Owoce", null, 1);

        var result = await handler.HandleAsync(request, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("Owoce", result.Value!.Name);
        Assert.True(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_NameWithMaxLength_ReturnsSuccess()
    {
        var fake = new FakeCategoryService();
        var handler = new CreateCategoryHandler(fake);
        var request = new CategoryRequest(new string('A', 200), null, 0);

        var result = await handler.HandleAsync(request, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_EmptyName_ReturnsNameRequired()
    {
        var fake = new FakeCategoryService();
        var handler = new CreateCategoryHandler(fake);
        var request = new CategoryRequest("", null, 0);

        var result = await handler.HandleAsync(request, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("name_required", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_WhitespaceName_ReturnsNameRequired()
    {
        var fake = new FakeCategoryService();
        var handler = new CreateCategoryHandler(fake);
        var request = new CategoryRequest("   ", null, 0);

        var result = await handler.HandleAsync(request, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("name_required", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_TooLongName_ReturnsNameTooLong()
    {
        var fake = new FakeCategoryService();
        var handler = new CreateCategoryHandler(fake);
        var request = new CategoryRequest(new string('A', 201), null, 0);

        var result = await handler.HandleAsync(request, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("name_too_long", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }
}
