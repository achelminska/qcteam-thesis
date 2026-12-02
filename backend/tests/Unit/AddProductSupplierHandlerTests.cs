using QCteam.Modules.Catalog.Features.ProductSuppliers;
using QCteam.Modules.Catalog.Features.ProductSuppliers.AddProductSupplier;

namespace Tests.Unit;

public class AddProductSupplierHandlerTests
{
    [Fact]
    public async Task HandleAsync_ValidRequest_ReturnsSuccess()
    {
        var fake = new FakeProductSupplierService();
        var handler = new AddProductSupplierHandler(fake);
        var supplierId = Guid.NewGuid();

        var result = await handler.HandleAsync(Guid.NewGuid(), new ProductSupplierRequest(supplierId), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(supplierId, result.Value!.SupplierId);
        Assert.True(fake.AddCalled);
    }

    [Fact]
    public async Task HandleAsync_EmptySupplierId_ReturnsSupplierRequired()
    {
        var fake = new FakeProductSupplierService();
        var handler = new AddProductSupplierHandler(fake);

        var result = await handler.HandleAsync(Guid.NewGuid(), new ProductSupplierRequest(Guid.Empty), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("supplier_required", result.Error!.Code);
        Assert.False(fake.AddCalled);
    }
}
