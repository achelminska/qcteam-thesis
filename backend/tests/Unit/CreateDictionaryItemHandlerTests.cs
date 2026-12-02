using QCteam.Modules.Catalog.Features.DictionaryItems;
using QCteam.Modules.Catalog.Features.DictionaryItems.CreateDictionaryItem;

namespace Tests.Unit;

public class CreateDictionaryItemHandlerTests
{
    [Fact]
    public async Task HandleAsync_ValidRequest_ReturnsSuccess()
    {
        var fake = new FakeDictionaryItemService();
        var handler = new CreateDictionaryItemHandler(fake);

        var result = await handler.HandleAsync(Guid.NewGuid(), new DictionaryItemRequest("Uszkodzone", 1), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("Uszkodzone", result.Value!.Value);
        Assert.True(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_EmptyValue_ReturnsValueRequired()
    {
        var fake = new FakeDictionaryItemService();
        var handler = new CreateDictionaryItemHandler(fake);

        var result = await handler.HandleAsync(Guid.NewGuid(), new DictionaryItemRequest("", 0), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("value_required", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }

    [Fact]
    public async Task HandleAsync_TooLongValue_ReturnsValueTooLong()
    {
        var fake = new FakeDictionaryItemService();
        var handler = new CreateDictionaryItemHandler(fake);

        var result = await handler.HandleAsync(Guid.NewGuid(), new DictionaryItemRequest(new string('A', 201), 0), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("value_too_long", result.Error!.Code);
        Assert.False(fake.CreateCalled);
    }
}
