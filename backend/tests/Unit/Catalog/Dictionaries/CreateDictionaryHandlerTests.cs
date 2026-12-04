using QCteam.Modules.Catalog.Features.Dictionaries;
using QCteam.Modules.Catalog.Features.Dictionaries.CreateDictionary;

namespace Tests.Unit;

public class CreateDictionaryHandlerTests
{
    [Fact]
    public async Task HandleAsync_ValidRequest_ReturnsSuccess()
    {
        var fake = new FakeDictionaryService();
        var handler = new CreateDictionaryHandler(fake);

        var result = await handler.HandleAsync(new DictionaryRequest("Stan opakowania"), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("Stan opakowania", result.Value!.Name);
        Assert.True(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_EmptyName_ReturnsNameRequired()
    {
        var fake = new FakeDictionaryService();
        var handler = new CreateDictionaryHandler(fake);

        var result = await handler.HandleAsync(new DictionaryRequest("  "), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("name_required", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_TooLongName_ReturnsNameTooLong()
    {
        var fake = new FakeDictionaryService();
        var handler = new CreateDictionaryHandler(fake);

        var result = await handler.HandleAsync(new DictionaryRequest(new string('A', 201)), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("name_too_long", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }
}
