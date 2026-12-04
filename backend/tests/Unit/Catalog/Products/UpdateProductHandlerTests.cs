using QCteam.Modules.Catalog.Features.Products;
using QCteam.Modules.Catalog.Features.Products.UpdateProduct;

namespace Tests.Unit;

public class UpdateProductHandlerTests
{
    private static ProductRequest ValidRequest() => new(
        ArticleId: "12345",
        Name: "Banany bio",
        CategoryId: Guid.NewGuid(),
        IsBio: true,
        BarcodeCu: null,
        BarcodeTu: null,
        CusPerTu: null,
        PiecesPerCu: null,
        WeightPerCu: null,
        ConsumerAppUrl: null);

    [Fact]
    public async Task HandleAsync_ValidRequest_ReturnsSuccess()
    {
        var fake = new FakeProductService();
        var handler = new UpdateProductHandler(fake);

        var result = await handler.HandleAsync(Guid.NewGuid(), ValidRequest(), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("Banany bio", result.Value!.Name);
        Assert.True(fake.UpdateCalled);
    }

    [Fact]
    public async Task HandleAsync_EmptyArticleId_ReturnsArticleIdRequired()
    {
        var fake = new FakeProductService();
        var handler = new UpdateProductHandler(fake);

        var result = await handler.HandleAsync(Guid.NewGuid(), ValidRequest() with { ArticleId = "" }, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("article_id_required", result.Error!.Code);
        Assert.False(fake.UpdateCalled);
    }

    [Fact]
    public async Task HandleAsync_TooLongArticleId_ReturnsArticleIdTooLong()
    {
        var fake = new FakeProductService();
        var handler = new UpdateProductHandler(fake);

        var result = await handler.HandleAsync(Guid.NewGuid(), ValidRequest() with { ArticleId = new string('1', 51) }, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("article_id_too_long", result.Error!.Code);
        Assert.False(fake.UpdateCalled);
    }

    [Fact]
    public async Task HandleAsync_EmptyName_ReturnsNameRequired()
    {
        var fake = new FakeProductService();
        var handler = new UpdateProductHandler(fake);

        var result = await handler.HandleAsync(Guid.NewGuid(), ValidRequest() with { Name = "" }, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("name_required", result.Error!.Code);
        Assert.False(fake.UpdateCalled);
    }
}
