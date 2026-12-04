using QCteam.Modules.Catalog.Domain;
using QCteam.Modules.Catalog.Features.Specifications;
using QCteam.Modules.Catalog.Features.Specifications.CreateSpecification;

namespace Tests.Unit;

public class CreateSpecificationHandlerTests
{
    private static SpecificationRequest ValidRequest() => new(
        ProductId: null,
        CategoryId: Guid.NewGuid(),
        Name: "Brix",
        Unit: "°Bx",
        Basis: SpecificationBasis.Piece,
        Min: 10m,
        Max: 14m);

    [Fact]
    public async Task HandleAsync_ValidRequest_ReturnsSuccess()
    {
        var fake = new FakeSpecificationService();
        var handler = new CreateSpecificationHandler(fake);

        var result = await handler.HandleAsync(ValidRequest(), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("Brix", result.Value!.Name);
        Assert.True(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_OnlyMin_ReturnsSuccess()
    {
        var fake = new FakeSpecificationService();
        var handler = new CreateSpecificationHandler(fake);

        var result = await handler.HandleAsync(ValidRequest() with { Max = null }, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_OnlyMax_ReturnsSuccess()
    {
        var fake = new FakeSpecificationService();
        var handler = new CreateSpecificationHandler(fake);

        var result = await handler.HandleAsync(ValidRequest() with { Min = null }, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_MinEqualToMax_ReturnsSuccess()
    {
        var fake = new FakeSpecificationService();
        var handler = new CreateSpecificationHandler(fake);

        var result = await handler.HandleAsync(ValidRequest() with { Min = 12m, Max = 12m }, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_EmptyName_ReturnsNameRequired()
    {
        var fake = new FakeSpecificationService();
        var handler = new CreateSpecificationHandler(fake);

        var result = await handler.HandleAsync(ValidRequest() with { Name = " " }, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("name_required", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_EmptyUnit_ReturnsUnitRequired()
    {
        var fake = new FakeSpecificationService();
        var handler = new CreateSpecificationHandler(fake);

        var result = await handler.HandleAsync(ValidRequest() with { Unit = "" }, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("unit_required", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_NoOwner_ReturnsOwnerRequired()
    {
        var fake = new FakeSpecificationService();
        var handler = new CreateSpecificationHandler(fake);

        var result = await handler.HandleAsync(ValidRequest() with { CategoryId = null }, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("specification_owner_required", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_BothProductAndCategory_ReturnsOwnerConflict()
    {
        var fake = new FakeSpecificationService();
        var handler = new CreateSpecificationHandler(fake);

        var result = await handler.HandleAsync(ValidRequest() with { ProductId = Guid.NewGuid() }, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("specification_owner_conflict", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_NoLimits_ReturnsLimitRequired()
    {
        var fake = new FakeSpecificationService();
        var handler = new CreateSpecificationHandler(fake);

        var result = await handler.HandleAsync(ValidRequest() with { Min = null, Max = null }, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("limit_required", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_MinGreaterThanMax_ReturnsLimitsInvalid()
    {
        var fake = new FakeSpecificationService();
        var handler = new CreateSpecificationHandler(fake);

        var result = await handler.HandleAsync(ValidRequest() with { Min = 15m, Max = 10m }, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("limits_invalid", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_UnknownBasis_ReturnsBasisInvalid()
    {
        var fake = new FakeSpecificationService();
        var handler = new CreateSpecificationHandler(fake);

        var result = await handler.HandleAsync(ValidRequest() with { Basis = (SpecificationBasis)99 }, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("basis_invalid", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }
}
