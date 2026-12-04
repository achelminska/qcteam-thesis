using QCteam.Modules.Catalog.Features.TemporarySpecifications;
using QCteam.Modules.Catalog.Features.TemporarySpecifications.CreateTemporarySpecification;

namespace Tests.Unit;

public class CreateTemporarySpecificationHandlerTests
{
    // zmiana istniejącej normy produktu
    private static TemporarySpecificationRequest ValidRequest() => new(
        SpecificationId: Guid.NewGuid(),
        SpecName: null,
        ProductId: Guid.NewGuid(),
        CategoryId: null,
        Min: 9m,
        Max: 12m,
        Unit: "°Bx",
        Note: "Mniej słodka partia",
        ExpiresAt: DateTime.UtcNow.AddDays(7));

    [Fact]
    public async Task HandleAsync_ChangeOfExistingSpecification_ReturnsSuccess()
    {
        var fake = new FakeTemporarySpecificationService();
        var handler = new CreateTemporarySpecificationHandler(fake);

        var result = await handler.HandleAsync(ValidRequest(), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_NewSpecificationWithNameOnly_ReturnsSuccess()
    {
        var fake = new FakeTemporarySpecificationService();
        var handler = new CreateTemporarySpecificationHandler(fake);
        var request = ValidRequest() with { SpecificationId = null, SpecName = "Twardość" };

        var result = await handler.HandleAsync(request, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_NoSpecificationAndNoName_ReturnsTargetRequired()
    {
        var fake = new FakeTemporarySpecificationService();
        var handler = new CreateTemporarySpecificationHandler(fake);
        var request = ValidRequest() with { SpecificationId = null, SpecName = "  " };

        var result = await handler.HandleAsync(request, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("spec_target_required", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_NoOwner_ReturnsOwnerRequired()
    {
        var fake = new FakeTemporarySpecificationService();
        var handler = new CreateTemporarySpecificationHandler(fake);

        var result = await handler.HandleAsync(ValidRequest() with { ProductId = null }, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("specification_owner_required", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_BothProductAndCategory_ReturnsOwnerConflict()
    {
        var fake = new FakeTemporarySpecificationService();
        var handler = new CreateTemporarySpecificationHandler(fake);

        var result = await handler.HandleAsync(ValidRequest() with { CategoryId = Guid.NewGuid() }, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("specification_owner_conflict", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_EmptyUnit_ReturnsUnitRequired()
    {
        var fake = new FakeTemporarySpecificationService();
        var handler = new CreateTemporarySpecificationHandler(fake);

        var result = await handler.HandleAsync(ValidRequest() with { Unit = "" }, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("unit_required", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_NoLimits_ReturnsLimitRequired()
    {
        var fake = new FakeTemporarySpecificationService();
        var handler = new CreateTemporarySpecificationHandler(fake);

        var result = await handler.HandleAsync(ValidRequest() with { Min = null, Max = null }, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("limit_required", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_MinGreaterThanMax_ReturnsLimitsInvalid()
    {
        var fake = new FakeTemporarySpecificationService();
        var handler = new CreateTemporarySpecificationHandler(fake);

        var result = await handler.HandleAsync(ValidRequest() with { Min = 15m, Max = 10m }, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("limits_invalid", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_TooLongNote_ReturnsNoteTooLong()
    {
        var fake = new FakeTemporarySpecificationService();
        var handler = new CreateTemporarySpecificationHandler(fake);

        var result = await handler.HandleAsync(ValidRequest() with { Note = new string('A', 501) }, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("note_too_long", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }
}
