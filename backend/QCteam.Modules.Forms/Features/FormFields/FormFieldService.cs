using Microsoft.EntityFrameworkCore;
using QCteam.Modules.Forms.Domain;
using QCteam.Modules.Forms.Features.Common;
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
        var context = await _db.FindContextAsync(moduleId);

        if (context is null)
            return Error.NotFound("form_module_not_found", "Form module not found.");

        var referenceError = await CheckReferencesAsync(request, context)
                             ?? await CheckSingletonAsync(request, context.TemplateId, null);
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

        var context = await _db.FindContextAsync(field.ModuleId);

        var referenceError = await CheckReferencesAsync(request, context!)
                             ?? await CheckSingletonAsync(request, context!.TemplateId, id);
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

    // Blok systemowy (poza Photos) może być w szablonie tylko raz, w dowolnym module. selfId to pole, które właśnie edytujemy.
    private async Task<Error?> CheckSingletonAsync(FormFieldRequest request, Guid templateId, Guid? selfId)
    {
        if (!request.Type.IsSingleton())
            return null;

        var moduleIds = _db.Set<FormModule>().Where(m => m.TemplateId == templateId).Select(m => m.Id);

        var exists = await _db.Set<FormField>()
            .AnyAsync(f => moduleIds.Contains(f.ModuleId) && f.Type == request.Type && f.Id != selfId);

        return exists
            ? Error.Conflict("system_field_exists", $"The {request.Type} block is already in this form.")
            : null;
    }

    // Słownik, norma i usterki muszą istnieć i pasować do warstwy. Szablon globalny nie zna produktu, więc może wskazać normę tylko po nazwie.
    private async Task<Error?> CheckReferencesAsync(FormFieldRequest request, ModuleContext context)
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
            if (context.Scope == FormTemplateScope.Global)
                return Error.Validation("specification_id_global", "A global template cannot point to one specification; use the specification name.");

            var specification = await _db.Set<CatalogSpecification>()
                .Where(s => s.Id == request.SpecificationId)
                .Select(s => new { s.CategoryId, s.ProductId })
                .FirstOrDefaultAsync();

            if (specification is null)
                return Error.Validation("specification_not_found", "The selected specification does not exist.");

            // norma produktu pasuje do warstwy tego produktu, norma kategorii do warstwy tej kategorii (lub podkategorii)
            var categoryIds = await _db.AllowedCategoryIdsAsync(context);

            var fits = specification.ProductId is not null
                ? specification.ProductId == context.ProductId
                : categoryIds.Contains(specification.CategoryId!.Value);

            if (!fits)
                return Error.Validation("specification_scoped", "This specification belongs to another category or product than this form layer.");
        }

        if (!string.IsNullOrWhiteSpace(request.SpecName))
        {
            var name = request.SpecName.Trim().ToLower();

            if (!await _db.Set<CatalogSpecification>().AnyAsync(s => s.Name.ToLower() == name))
                return Error.Validation("specification_not_found", "No specification with this name exists.");
        }

        return await DefectTypeReference.CheckAsync(_db, request.DefectBelowId, context)
               ?? await DefectTypeReference.CheckAsync(_db, request.DefectAboveId, context)
               ?? await DefectTypeReference.CheckAsync(_db, request.DefectMismatchId, context);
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
        field.DefectBelowId = request.DefectBelowId;
        field.DefectAboveId = request.DefectAboveId;
        field.DefectMismatchId = request.DefectMismatchId;
        field.SpecificationId = request.SpecificationId;
        field.SpecName = string.IsNullOrWhiteSpace(request.SpecName) ? null : request.SpecName.Trim();
        field.DictionaryId = request.DictionaryId;
        field.AllowPhotos = request.AllowPhotos;
        field.Key = string.IsNullOrWhiteSpace(request.Key) ? null : request.Key.Trim();
    }

    // internal, bo korzysta z niego też GetFormTemplate (całe drzewo szablonu)
    internal static FormFieldResponse ToResponse(FormField f) => new(
        f.Id, f.ModuleId, f.Type, f.Label, f.HelperText, f.Required, f.SortOrder, f.MeasurementCount,
        f.MeasureBasis, f.Min, f.Max, f.DefectBelowId, f.DefectAboveId, f.DefectMismatchId,
        f.SpecificationId, f.SpecName, f.DictionaryId, f.AllowPhotos, f.Key,
        f.IsActive, f.CreatedAt, f.UpdatedAt);
}
