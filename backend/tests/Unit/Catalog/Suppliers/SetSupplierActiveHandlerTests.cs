using QCteam.Modules.Catalog.Features;
using QCteam.Modules.Catalog.Features.Suppliers.SetSupplierActive;
using QCteam.SharedKernel;
using QCteam.SharedKernel.Http;

namespace Tests.Unit;

public class SetSupplierActiveHandlerTests
{
    [Fact]
    public async Task HandleAsync_MissingIsActive_ReturnsIsActiveRequired()
    {
        var handler = new SetSupplierActiveHandler(new FakeSupplierService());

        var result = await handler.HandleAsync(Guid.NewGuid(), new SetActiveRequest(null));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Validation, result.Error!.Type);
        Assert.Equal("is_active_required", result.Error.Code);
    }
}
