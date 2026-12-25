using QCteam.Modules.Forms.Features.FormFields;
using QCteam.SharedKernel;

namespace Tests.Unit;

public class FakeFormFieldService : IFormFieldService
{
    public bool CreateCalled { get; private set; }
    public bool UpdateCalled { get; private set; }

    public Task<Result<FormFieldResponse>> CreateAsync(Guid moduleId, FormFieldRequest request)
    {
        CreateCalled = true;
        return Task.FromResult<Result<FormFieldResponse>>(ToResponse(moduleId, request));
    }

    public Task<Result<FormFieldResponse>> UpdateAsync(Guid id, FormFieldRequest request)
    {
        UpdateCalled = true;
        return Task.FromResult<Result<FormFieldResponse>>(ToResponse(Guid.NewGuid(), request));
    }

    public Task<Result> DeleteAsync(Guid id)
        => throw new NotImplementedException();

    private static FormFieldResponse ToResponse(Guid moduleId, FormFieldRequest r) => new(
        Guid.NewGuid(), moduleId, r.Type, r.Label, r.HelperText, r.Required, r.SortOrder, r.MeasurementCount,
        r.MeasureBasis, r.Min, r.Max, r.DefectBelowId, r.DefectAboveId, r.DefectMismatchId,
        r.SpecificationId, r.SpecName, r.DictionaryId, r.AllowPhotos, r.Key,
        true, DateTime.UtcNow, DateTime.UtcNow);
}
