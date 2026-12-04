using QCteam.Modules.Catalog.Features.Products;
using QCteam.Modules.Catalog.Features.Products.CreateProduct;

namespace Tests.Unit;

public class CreateProductHandlerTests
{
    private static ProductRequest ValidRequest() => new(
        ArticleId: "12345",
        Name: "Banany",
        CategoryId: Guid.NewGuid(),
        IsBio: false,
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
        var handler = new CreateProductHandler(fake);

        var result = await handler.HandleAsync(ValidRequest(), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("Banany", result.Value!.Name);
        Assert.True(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_AllOptionalFieldsFilled_ReturnsSuccess()
    {
        var fake = new FakeProductService();
        var handler = new CreateProductHandler(fake);
        var request = ValidRequest() with
        {
            IsBio = true,
            BarcodeCu = "8712345678901",
            BarcodeTu = "8712345678918",
            CusPerTu = 12,
            PiecesPerCu = 6,
            WeightPerCu = 0.75m,
            ConsumerAppUrl = "https://example.com/banany"
        };

        var result = await handler.HandleAsync(request, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_EmptyArticleId_ReturnsArticleIdRequired()
    {
        var fake = new FakeProductService();
        var handler = new CreateProductHandler(fake);

        var result = await handler.HandleAsync(ValidRequest() with { ArticleId = "  " }, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("article_id_required", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_EmptyName_ReturnsNameRequired()
    {
        var fake = new FakeProductService();
        var handler = new CreateProductHandler(fake);

        var result = await handler.HandleAsync(ValidRequest() with { Name = "" }, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("name_required", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_TooLongName_ReturnsNameTooLong()
    {
        var fake = new FakeProductService();
        var handler = new CreateProductHandler(fake);

        var result = await handler.HandleAsync(ValidRequest() with { Name = new string('A', 201) }, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("name_too_long", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_EmptyCategoryId_ReturnsCategoryRequired()
    {
        var fake = new FakeProductService();
        var handler = new CreateProductHandler(fake);

        var result = await handler.HandleAsync(ValidRequest() with { CategoryId = Guid.Empty }, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("category_required", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_ZeroCusPerTu_ReturnsQuantityInvalid()
    {
        var fake = new FakeProductService();
        var handler = new CreateProductHandler(fake);

        var result = await handler.HandleAsync(ValidRequest() with { CusPerTu = 0 }, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("quantity_invalid", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_NegativeWeight_ReturnsQuantityInvalid()
    {
        var fake = new FakeProductService();
        var handler = new CreateProductHandler(fake);

        var result = await handler.HandleAsync(ValidRequest() with { WeightPerCu = -1m }, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("quantity_invalid", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_InvalidConsumerAppUrl_ReturnsConsumerAppUrlInvalid()
    {
        var fake = new FakeProductService();
        var handler = new CreateProductHandler(fake);

        var result = await handler.HandleAsync(ValidRequest() with { ConsumerAppUrl = "to nie jest link" }, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("consumer_app_url_invalid", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }
}
