using Microsoft.EntityFrameworkCore;
using QCteam.Modules.Forms.Domain;
using QCteam.SharedKernel;
using CatalogDictionary = QCteam.Modules.Catalog.Domain.Dictionary;
using CatalogSpecification = QCteam.Modules.Catalog.Domain.Specification;

namespace QCteam.Modules.Forms.Features.FormFields;

public class FormFieldService : IFormFieldService
{
    private readonly IAppDbContext _db;

    public FormFieldService(IAppDbContext db) => _db = db;

    public async Task<Result<FormFieldResponse>> CreateAsync(Guid moduleId, FormFieldRequest request)
    {
        var scope = await ScopeOfModuleAsync(moduleId);

        if (scope is null)
            return Error.NotFound("form_module_not_found", "Form module not found.");

        var referenceError = await CheckReferencesAsync(request, scope.Value);
        if (referenceError is not null)
            return referenceError;

        var field = new FormField { ModuleId = moduleId };
        Apply(field, request);

        _db.Set<FormField>().Add(field);
        await _db.SaveChangesAsync();

        return ToResponse(field);
    }

    public async Task<Result<FormFieldResponse>> UpdateAsync(Guid id, FormFieldRequest request)
    {
        var field = await _db.Set<FormField>().FirstOrDefaultAsync(f => f.Id == id);

        if (field is null)
            return Error.NotFound("form_field_not_found", "Form field not found.");

        var scope = await ScopeOfModuleAsync(field.ModuleId);

        var referenceError = await CheckReferencesAsync(request, scope!.Value);
        if (referenceError is not null)
            return referenceError;

        Apply(field, request);

        await _db.SaveChangesAsync();

        return ToResponse(field);
    }

    // Usuwanie jest miękkie (DeletedAt): rekord znika z formularza, ale zostaje w bazie.
    public async Task<Result> DeleteAsync(Guid id)
    {
        var field = await _db.Set<FormField>().FirstOrDefaultAsync(f => f.Id == id);

        if (field is null)
            return Error.NotFound("form_field_not_found", "Form field not found.");

        field.SoftDelete(DateTime.UtcNow);

        await _db.SaveChangesAsync();

        return Result.Success();
    }

    // Warstwa szablonu, do którego należy moduł; null, gdy modułu nie ma.
    private async Task<FormTemplateScope?> ScopeOfModuleAsync(Guid moduleId)
    {
        var templateId = await _db.Set<FormModule>()
            .Where(m => m.Id == moduleId)
            .Select(m => (Guid?)m.TemplateId)
            .FirstOrDefaultAsync();

        if (templateId is null)
            return null;

        return await _db.Set<FormTemplate>()
            .Where(t => t.Id == templateId)
            .Select(t => t.Scope)
            .FirstAsync();
    }

    // Słownik i norma muszą istnieć. Szablon globalny nie zna produktu, więc może wskazać normę tylko po nazwie.
    private async Task<Error?> CheckReferencesAsync(FormFieldRequest request, FormTemplateScope scope)
    {
        if (request.DictionaryId is not null)
        {
            var active = await _db.Set<CatalogDictionary>()
                .Where(d => d.Id == request.DictionaryId)
                .Select(d => (bool?)d.IsActive)
                .FirstOrDefaultAsync();

            if (active is null)
                return Error.Validation("dictionary_not_found", "The selected dictionary does not exist.");

            if (active == false)
                return Error.Validation("dictionary_inactive", "The selected dictionary is inactive.");
        }

        if (request.SpecificationId is not null)
        {
            if (scope == FormTemplateScope.Global)
                return Error.Validation("specification_id_global", "A global template cannot point to one specification; use the specification name.");

            if (!await _db.Set<CatalogSpecification>().AnyAsync(s => s.Id == request.SpecificationId))
                return Error.Validation("specification_not_found", "The selected specification does not exist.");
        }

        if (!string.IsNullOrWhiteSpace(request.SpecName))
        {
            var name = request.SpecName.Trim().ToLower();

            if (!await _db.Set<CatalogSpecification>().AnyAsync(s => s.Name.ToLower() == name))
                return Error.Validation("specification_not_found", "No specification with this name exists.");
        }

        return null;
    }

    private static void Apply(FormField field, FormFieldRequest request)
    {
        field.Type = request.Type;
        field.Label = request.Label.Trim();
        field.HelperText = string.IsNullOrWhiteSpace(request.HelperText) ? null : request.HelperText.Trim();
        field.Required = request.Required;
        field.SortOrder = request.SortOrder;
        field.MeasurementCount = request.MeasurementCount;
        field.MeasureBasis = request.MeasureBasis;
        field.Min = request.Min;
        field.Max = request.Max;
        field.SpecificationId = request.SpecificationId;
        field.SpecName = string.IsNullOrWhiteSpace(request.SpecName) ? null : request.SpecName.Trim();
        field.DictionaryId = request.DictionaryId;
        field.AllowPhotos = request.AllowPhotos;
    }

    // internal, bo korzysta z niego też GetFormTemplate (całe drzewo szablonu)
    internal static FormFieldResponse ToResponse(FormField f) => new(
        f.Id, f.ModuleId, f.Type, f.Label, f.HelperText, f.Required, f.SortOrder, f.MeasurementCount,
        f.MeasureBasis, f.Min, f.Max, f.SpecificationId, f.SpecName, f.DictionaryId, f.AllowPhotos,
        f.IsActive, f.CreatedAt, f.UpdatedAt);
}
