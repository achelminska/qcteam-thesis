using QCteam.Modules.Catalog.Features.Contracts;
using QCteam.Modules.Catalog.Features.CreateSupplier;

namespace Tests.Unit;

public class CreateSupplierHandlerTests
{
    [Fact]
    public async Task HandleAsync_EmptyName_ReturnsNameRequired()
    {
        var fake = new FakeSupplierService();
        var handler = new CreateSupplierHandler(fake);
        var request = new SupplierRequest("", null, null, null, null);

        var result = await handler.HandleAsync(request, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal("name_required", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }
}