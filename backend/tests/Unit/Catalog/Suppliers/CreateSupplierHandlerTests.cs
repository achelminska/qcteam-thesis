using QCteam.Modules.Catalog.Features.Suppliers;
using QCteam.Modules.Catalog.Features.Suppliers.CreateSupplier;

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

    [Fact]
    public async Task HandleAsync_WhitespaceName_ReturnsNameRequired()
    {
        var fake = new FakeSupplierService();
        var handler = new CreateSupplierHandler(fake);
        var request = new SupplierRequest("   ", null, null, null, null);

        var result = await handler.HandleAsync(request, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal("name_required", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_TooLongName_ReturnsNameTooLong()
    {
        var fake = new FakeSupplierService();
        var handler = new CreateSupplierHandler(fake);
        var request = new SupplierRequest(new string('A', 201), null, null, null, null);

        var result = await handler.HandleAsync(request, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal("name_too_long", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_InvalidEmail_ReturnsEmailInvalid()
    {
        var fake = new FakeSupplierService();
        var handler = new CreateSupplierHandler(fake);
        var request = new SupplierRequest("Fresh Fields", null, "bez-malpy", null, null);

        var result = await handler.HandleAsync(request, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal("email_invalid", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_ValidRequest_CallsServiceAndSucceeds()
    {
        var fake = new FakeSupplierService();
        var handler = new CreateSupplierHandler(fake);
        var request = new SupplierRequest("Fresh Fields", null, "a@b.nl", null, null);

        var result = await handler.HandleAsync(request, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(fake.CreateCalled);
    }
}