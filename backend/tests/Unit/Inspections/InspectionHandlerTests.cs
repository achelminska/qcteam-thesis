using QCteam.Modules.Inspections.Domain;
using QCteam.Modules.Inspections.Features.Inspections;
using QCteam.Modules.Inspections.Features.Inspections.CompleteInspection;
using QCteam.Modules.Inspections.Features.Inspections.CreateInspection;
using QCteam.Modules.Inspections.Features.Inspections.SaveInspection;
using QCteam.SharedKernel;

namespace Tests.Unit;

public class InspectionHandlerTests
{
    // Handlery sprawdzają tylko format żądania, więc serwis nigdy nie powinien być wołany przy błędnym żądaniu.
    private class FakeInspectionService : IInspectionService
    {
        public bool Called { get; private set; }

        private Result<InspectionResponse> Called_() { Called = true; return Error.Validation("fake", "fake"); }

        public Task<Result<InspectionResponse>> CreateAsync(Guid userId, CreateInspectionRequest request) => Task.FromResult(Called_());
        public Task<Result<InspectionResponse>> SaveAsync(Guid id, Guid userId, bool isHead, SaveInspectionRequest request) => Task.FromResult(Called_());
        public Task<Result<InspectionResponse>> CompleteAsync(Guid id, Guid userId, bool isHead, CompleteInspectionRequest request) => Task.FromResult(Called_());
        public Task<Result<InspectionResponse>> GetAsync(Guid id, CancellationToken ct) => throw new NotImplementedException();
        public Task<Result<List<InspectionSummary>>> ListAsync(InspectionFilter filter, Guid userId, CancellationToken ct) => throw new NotImplementedException();
        public Task<Result> CancelAsync(Guid id, Guid userId, bool isHead) => throw new NotImplementedException();
        public Task<Result> DeleteAsync(Guid id, Guid userId, bool isHead) => throw new NotImplementedException();
        public Task<Result> RestoreAsync(Guid id, Guid userId, bool isHead) => throw new NotImplementedException();
    }

    private static SaveInspectionRequest Save(List<AnswerRequest>? answers = null, List<RemarkRequest>? remarks = null,
        int? sampleTu = null, List<string>? pallets = null) => new(null, null, sampleTu, null, null, null, answers, remarks, pallets);

    private static async Task<(Result Result, FakeInspectionService Service)> RunSave(SaveInspectionRequest request)
    {
        var fake = new FakeInspectionService();
        var result = await new SaveInspectionHandler(fake).HandleAsync(Guid.NewGuid(), Guid.NewGuid(), false, request);
        return (result, fake);
    }

    [Fact]
    public async Task Create_TooLongPurchaseOrder_ReturnsValidationError()
    {
        var fake = new FakeInspectionService();

        var result = await new CreateInspectionHandler(fake)
            .HandleAsync(Guid.NewGuid(), new CreateInspectionRequest(Guid.NewGuid(), Guid.NewGuid(), new string('x', 101)));

        Assert.False(result.IsSuccess);
        Assert.False(fake.Called);
    }

    [Fact]
    public async Task Save_ValidRequest_ReachesTheService()
    {
        var (_, service) = await RunSave(Save());

        Assert.True(service.Called);
    }

    [Fact]
    public async Task Save_TooLongPalletNumber_ReturnsValidationError()
    {
        var (result, service) = await RunSave(Save(pallets: [new string('x', 51)]));

        Assert.False(result.IsSuccess);
        Assert.False(service.Called);
    }

    [Fact]
    public async Task Save_NonPositiveSample_ReturnsValidationError()
    {
        var (result, service) = await RunSave(Save(sampleTu: 0));

        Assert.False(result.IsSuccess);
        Assert.False(service.Called);
    }

    [Fact]
    public async Task Save_TwoAnswersForOneField_ReturnsValidationError()
    {
        var field = Guid.NewGuid();

        var (result, service) = await RunSave(Save(answers: [new AnswerRequest(field, "a"), new AnswerRequest(field, "b")]));

        Assert.False(result.IsSuccess);
        Assert.False(service.Called);
    }

    [Fact]
    public async Task Save_RepeatedMeasurementIndex_ReturnsValidationError()
    {
        var answer = new AnswerRequest(Guid.NewGuid(), null, [new MeasurementRequest(0, 1), new MeasurementRequest(0, 2)]);

        var (result, service) = await RunSave(Save(answers: [answer]));

        Assert.False(result.IsSuccess);
        Assert.False(service.Called);
    }

    [Fact]
    public async Task Save_NegativeRemarkValue_ReturnsValidationError()
    {
        var remark = new RemarkRequest(Guid.NewGuid(), null, RemarkMode.PieceCount, -1);

        var (result, service) = await RunSave(Save(remarks: [remark]));

        Assert.False(result.IsSuccess);
        Assert.False(service.Called);
    }

    [Fact]
    public async Task Complete_UnknownResult_ReturnsValidationError()
    {
        var fake = new FakeInspectionService();

        var result = await new CompleteInspectionHandler(fake)
            .HandleAsync(Guid.NewGuid(), Guid.NewGuid(), false, new CompleteInspectionRequest((InspectionResult)99, null));

        Assert.False(result.IsSuccess);
        Assert.False(fake.Called);
    }
}
