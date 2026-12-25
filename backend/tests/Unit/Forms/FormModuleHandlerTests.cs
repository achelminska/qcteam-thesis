using QCteam.Modules.Forms.Features.FormModules;
using QCteam.Modules.Forms.Features.FormModules.CreateFormModule;
using QCteam.Modules.Forms.Features.FormModules.UpdateFormModule;
using QCteam.SharedKernel;

namespace Tests.Unit;

public class FormModuleHandlerTests
{
    private class FakeFormModuleService : IFormModuleService
    {
        public bool Called { get; private set; }

        public Task<Result<FormModuleResponse>> CreateAsync(Guid templateId, FormModuleRequest request)
        {
            Called = true;
            return Task.FromResult<Result<FormModuleResponse>>(
                new FormModuleResponse(Guid.NewGuid(), templateId, request.Name, request.SortOrder, true, DateTime.UtcNow, DateTime.UtcNow));
        }

        public Task<Result<FormModuleResponse>> UpdateAsync(Guid id, FormModuleRequest request)
        {
            Called = true;
            return Task.FromResult<Result<FormModuleResponse>>(
                new FormModuleResponse(id, Guid.NewGuid(), request.Name, request.SortOrder, true, DateTime.UtcNow, DateTime.UtcNow));
        }

        public Task<Result> DeleteAsync(Guid id) => throw new NotImplementedException();
    }

    [Fact]
    public async Task Create_ValidRequest_ReturnsSuccess()
    {
        var fake = new FakeFormModuleService();

        var result = await new CreateFormModuleHandler(fake).HandleAsync(Guid.NewGuid(), new FormModuleRequest("Quality", 0));

        Assert.True(result.IsSuccess);
        Assert.True(fake.Called);
    }

    [Fact]
    public async Task Create_EmptyName_ReturnsNameRequired()
    {
        var fake = new FakeFormModuleService();

        var result = await new CreateFormModuleHandler(fake).HandleAsync(Guid.NewGuid(), new FormModuleRequest(" ", 0));

        Assert.Equal("name_required", result.Error!.Code);
        Assert.False(fake.Called);
    }

    [Fact]
    public async Task Update_NegativeSortOrder_ReturnsSortOrderInvalid()
    {
        var fake = new FakeFormModuleService();

        var result = await new UpdateFormModuleHandler(fake).HandleAsync(Guid.NewGuid(), new FormModuleRequest("Quality", -1));

        Assert.Equal("sort_order_invalid", result.Error!.Code);
        Assert.False(fake.Called);
    }
}
