using QCteam.Modules.Forms.Features.EffectiveForms;
using QCteam.Modules.Forms.Features.EffectiveForms.GetEffectiveForm;
using QCteam.SharedKernel;

namespace Tests.Unit;

public class GetEffectiveFormHandlerTests
{
    private class FakeEffectiveFormService : IEffectiveFormService
    {
        public bool Called { get; private set; }

        public Task<Result<EffectiveFormResponse>> GetAsync(Guid inspectionTypeId, Guid? categoryId, Guid? productId, CancellationToken ct)
        {
            Called = true;
            return Task.FromResult<Result<EffectiveFormResponse>>(
                new EffectiveFormResponse(inspectionTypeId, [], [], []));
        }
    }

    [Fact]
    public async Task Get_ForProduct_ReturnsSuccess()
    {
        var fake = new FakeEffectiveFormService();

        var result = await new GetEffectiveFormHandler(fake).HandleAsync(Guid.NewGuid(), null, Guid.NewGuid(), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(fake.Called);
    }

    [Fact]
    public async Task Get_EmptyInspectionType_ReturnsValidationError()
    {
        var fake = new FakeEffectiveFormService();

        var result = await new GetEffectiveFormHandler(fake).HandleAsync(Guid.Empty, null, null, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.False(fake.Called);
    }

    [Fact]
    public async Task Get_CategoryAndProduct_ReturnsValidationError()
    {
        var fake = new FakeEffectiveFormService();

        var result = await new GetEffectiveFormHandler(fake).HandleAsync(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.False(fake.Called);
    }
}
