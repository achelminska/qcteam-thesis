using QCteam.Modules.Catalog.Features.Suppliers.UpdateSupplier;
using QCteam.Modules.Catalog.Features.Suppliers;

namespace Tests.Unit;

public class UpdateSupplierHandlerTests
{
    [Fact]
    public async Task HandleAsync_ValidRequest_ReturnsSuccess()
    {
        var fake = new FakeSupplierService();
        var handler = new UpdateSupplierHandler(fake);
        var request = new SupplierRequest("Fresh Fields", null, "a@b.nl", null, null);

        var result = await handler.HandleAsync(Guid.NewGuid(), request, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("Fresh Fields", result.Value!.Name);
        Assert.Equal("a@b.nl", result.Value!.Email);
    }

        [Fact]
    public async Task HandleAsync_EmptyName_ReturnsNameRequired()
    {
        var fake = new FakeSupplierService();
        var handler = new UpdateSupplierHandler(fake);
        var request = new SupplierRequest("", null, null, null, null);

        var result = await handler.HandleAsync(Guid.NewGuid(), request, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("name_required", result.Error!.Code);
        Assert.False(fake.UpdateCalled);
    }

    [Fact]
    public async Task HandleAsync_InvalidEmail_ReturnsEmailInvalid()
    {
        var fake = new FakeSupplierService();
        var handler = new UpdateSupplierHandler(fake);
        var request = new SupplierRequest("Fresh Fields", null, "bez-malpy", null, null);

        var result = await handler.HandleAsync(Guid.NewGuid(), request, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("email_invalid", result.Error!.Code);
        Assert.False(fake.UpdateCalled);
    }

    [Fact]
    public async Task HandleAsync_TooLongName_ReturnsNameTooLong()
    {
        var fake = new FakeSupplierService();
        var handler = new UpdateSupplierHandler(fake);
        var request = new SupplierRequest(new string('A', 201), null, null, null, null);

        var result = await handler.HandleAsync(Guid.NewGuid(), request, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("name_too_long", result.Error!.Code);
        Assert.False(fake.UpdateCalled);
    }

    [Fact]
    public async Task HandleAsync_WhitespaceName_ReturnsNameRequired()
    {
        var fake = new FakeSupplierService();
        var handler = new UpdateSupplierHandler(fake);
        var request = new SupplierRequest("   ", null, null, null, null);

        var result = await handler.HandleAsync(Guid.NewGuid(), request, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("name_required", result.Error!.Code);
        Assert.False(fake.UpdateCalled);
    }


}