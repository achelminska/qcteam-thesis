using QCteam.Modules.Forms.Domain;
using QCteam.Modules.Forms.Features.FormTemplates;
using QCteam.Modules.Forms.Features.FormTemplates.CreateFormTemplate;
using QCteam.SharedKernel;

namespace Tests.Unit;

public class CreateFormTemplateHandlerTests
{
    private class FakeFormTemplateService : IFormTemplateService
    {
        public bool Called { get; private set; }

        public Task<Result<FormTemplateSummary>> CreateAsync(FormTemplateRequest request)
        {
            Called = true;
            return Task.FromResult<Result<FormTemplateSummary>>(new FormTemplateSummary(
                Guid.NewGuid(), request.InspectionTypeId, request.Scope, request.CategoryId, request.ProductId,
                null, null, true, DateTime.UtcNow, DateTime.UtcNow));
        }

        public Task<Result<FormTemplateResponse>> GetAsync(Guid id, CancellationToken ct) => throw new NotImplementedException();
        public Task<Result<List<FormTemplateSummary>>> ListAsync(Guid? inspectionTypeId, bool includeInactive, CancellationToken ct) => throw new NotImplementedException();
        public Task<Result> DeactivateAsync(Guid id) => throw new NotImplementedException();
        public Task<Result> ActivateAsync(Guid id) => throw new NotImplementedException();
    }

    [Fact]
    public async Task Create_Global_ReturnsSuccess()
    {
        var fake = new FakeFormTemplateService();

        var result = await new CreateFormTemplateHandler(fake).HandleAsync(new FormTemplateRequest(Guid.NewGuid()));

        Assert.True(result.IsSuccess);
        Assert.True(fake.Called);
    }

    [Fact]
    public async Task Create_Category_WithCategory_ReturnsSuccess()
    {
        var fake = new FakeFormTemplateService();

        var result = await new CreateFormTemplateHandler(fake)
            .HandleAsync(new FormTemplateRequest(Guid.NewGuid(), FormTemplateScope.Category, Guid.NewGuid()));

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task Create_Product_WithProduct_ReturnsSuccess()
    {
        var fake = new FakeFormTemplateService();

        var result = await new CreateFormTemplateHandler(fake)
            .HandleAsync(new FormTemplateRequest(Guid.NewGuid(), FormTemplateScope.Product, null, Guid.NewGuid()));

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task Create_EmptyInspectionType_ReturnsValidationError()
    {
        var fake = new FakeFormTemplateService();

        var result = await new CreateFormTemplateHandler(fake).HandleAsync(new FormTemplateRequest(Guid.Empty));

        Assert.False(result.IsSuccess);
        Assert.False(fake.Called);
    }

    [Fact]
    public async Task Create_GlobalWithCategory_ReturnsValidationError()
    {
        var fake = new FakeFormTemplateService();

        var result = await new CreateFormTemplateHandler(fake)
            .HandleAsync(new FormTemplateRequest(Guid.NewGuid(), FormTemplateScope.Global, Guid.NewGuid()));

        Assert.False(result.IsSuccess);
        Assert.False(fake.Called);
    }

    [Fact]
    public async Task Create_CategoryWithoutCategory_ReturnsValidationError()
    {
        var fake = new FakeFormTemplateService();

        var result = await new CreateFormTemplateHandler(fake)
            .HandleAsync(new FormTemplateRequest(Guid.NewGuid(), FormTemplateScope.Category));

        Assert.False(result.IsSuccess);
        Assert.False(fake.Called);
    }

    [Fact]
    public async Task Create_CategoryWithProduct_ReturnsValidationError()
    {
        var fake = new FakeFormTemplateService();

        var result = await new CreateFormTemplateHandler(fake)
            .HandleAsync(new FormTemplateRequest(Guid.NewGuid(), FormTemplateScope.Category, Guid.NewGuid(), Guid.NewGuid()));

        Assert.False(result.IsSuccess);
        Assert.False(fake.Called);
    }

    [Fact]
    public async Task Create_ProductWithoutProduct_ReturnsValidationError()
    {
        var fake = new FakeFormTemplateService();

        var result = await new CreateFormTemplateHandler(fake)
            .HandleAsync(new FormTemplateRequest(Guid.NewGuid(), FormTemplateScope.Product));

        Assert.False(result.IsSuccess);
        Assert.False(fake.Called);
    }
}
