using QCteam.Modules.Catalog.Domain;
using QCteam.Modules.Catalog.Features.Specifications;
using QCteam.Modules.Catalog.Features.Specifications.UpdateSpecification;

namespace Tests.Unit;

public class UpdateSpecificationHandlerTests
{
    private static SpecificationRequest ValidRequest() => new(
        ProductId: Guid.NewGuid(),
        CategoryId: null,
        Name: "Waga",
        Unit: "g",
        Basis: SpecificationBasis.Cu,
        Min: 450m,
        Max: 550m);

    [Fact]
    public async Task HandleAsync_ValidRequest_ReturnsSuccess()
    {
        var fake = new FakeSpecificationService();
        var handler = new UpdateSpecificationHandler(fake);

        var result = await handler.HandleAsync(Guid.NewGuid(), ValidRequest(), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("Waga", result.Value!.Name);
        Assert.True(fake.UpdateCalled);
    }

    [Fact]
    public async Task HandleAsync_MinGreaterThanMax_ReturnsLimitsInvalid()
    {
        var fake = new FakeSpecificationService();
        var handler = new UpdateSpecificationHandler(fake);

        var result = await handler.HandleAsync(Guid.NewGuid(), ValidRequest() with { Min = 600m }, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("limits_invalid", result.Error!.Code);
        Assert.False(fake.UpdateCalled);
    }
}
