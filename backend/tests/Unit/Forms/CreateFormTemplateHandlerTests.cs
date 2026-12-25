using QCteam.Modules.Forms.Domain;
using QCteam.Modules.Forms.Features.FormTemplates;
using QCteam.Modules.Forms.Features.FormTemplates.CreateFormTemplate;

namespace Tests.Unit;

public class CreateFormTemplateHandlerTests
{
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
