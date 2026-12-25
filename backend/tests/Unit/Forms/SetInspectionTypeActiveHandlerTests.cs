using QCteam.Modules.Forms.Features.InspectionTypes.SetInspectionTypeActive;
using QCteam.SharedKernel;
using QCteam.SharedKernel.Http;

namespace Tests.Unit;

public class SetInspectionTypeActiveHandlerTests
{
    [Fact]
    public async Task HandleAsync_MissingIsActive_ReturnsIsActiveRequired()
    {
        var handler = new SetInspectionTypeActiveHandler(new FakeInspectionTypeService());

        var result = await handler.HandleAsync(Guid.NewGuid(), new SetActiveRequest(null));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Validation, result.Error!.Type);
        Assert.Equal("is_active_required", result.Error.Code);
    }
}
