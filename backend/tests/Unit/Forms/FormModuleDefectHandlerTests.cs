using QCteam.Modules.Forms.Features.FormModuleDefects;
using QCteam.Modules.Forms.Features.FormModuleDefects.CreateFormModuleDefect;
using QCteam.Modules.Forms.Features.FormModuleDefects.UpdateFormModuleDefect;
using QCteam.SharedKernel;

namespace Tests.Unit;

public class FormModuleDefectHandlerTests
{
    private class FakeFormModuleDefectService : IFormModuleDefectService
    {
        public bool Called { get; private set; }

        public Task<Result<FormModuleDefectResponse>> CreateAsync(Guid moduleId, FormModuleDefectRequest request)
        {
            Called = true;
            return Task.FromResult<Result<FormModuleDefectResponse>>(
                new FormModuleDefectResponse(Guid.NewGuid(), moduleId, request.DefectTypeId, request.SortOrder, true, DateTime.UtcNow, DateTime.UtcNow));
        }

        public Task<Result<FormModuleDefectResponse>> UpdateAsync(Guid id, FormModuleDefectRequest request)
        {
            Called = true;
            return Task.FromResult<Result<FormModuleDefectResponse>>(
                new FormModuleDefectResponse(id, Guid.NewGuid(), request.DefectTypeId, request.SortOrder, true, DateTime.UtcNow, DateTime.UtcNow));
        }

        public Task<Result> DeleteAsync(Guid id) => throw new NotImplementedException();
    }

    [Fact]
    public async Task Create_ValidRequest_ReturnsSuccess()
    {
        var fake = new FakeFormModuleDefectService();

        var result = await new CreateFormModuleDefectHandler(fake).HandleAsync(Guid.NewGuid(), new FormModuleDefectRequest(Guid.NewGuid(), 0));

        Assert.True(result.IsSuccess);
        Assert.True(fake.Called);
    }

    [Fact]
    public async Task Create_EmptyDefectType_ReturnsDefectTypeRequired()
    {
        var fake = new FakeFormModuleDefectService();

        var result = await new CreateFormModuleDefectHandler(fake).HandleAsync(Guid.NewGuid(), new FormModuleDefectRequest(Guid.Empty, 0));

        Assert.Equal("defect_type_required", result.Error!.Code);
        Assert.False(fake.Called);
    }

    [Fact]
    public async Task Update_NegativeSortOrder_ReturnsSortOrderInvalid()
    {
        var fake = new FakeFormModuleDefectService();

        var result = await new UpdateFormModuleDefectHandler(fake).HandleAsync(Guid.NewGuid(), new FormModuleDefectRequest(Guid.NewGuid(), -1));

        Assert.Equal("sort_order_invalid", result.Error!.Code);
        Assert.False(fake.Called);
    }
}
