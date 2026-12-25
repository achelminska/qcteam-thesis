using Microsoft.EntityFrameworkCore;
using QCteam.Modules.Catalog.Domain;
using QCteam.Modules.Forms.Domain;
using QCteam.Modules.Forms.Features.EffectiveForms;
using QCteam.Modules.Identity.Domain;
using QCteam.Modules.Inspections.Domain;
using QCteam.Modules.Inspections.Features.Pallets;
using QCteam.Modules.Inspections.Features.Photos;
using QCteam.SharedKernel;

namespace QCteam.Modules.Inspections.Features.Inspections;

public class InspectionService : IInspectionService
{
    private readonly IAppDbContext _db;
    private readonly IEffectiveFormService _forms;
    private readonly IPalletService _pallets;

    public InspectionService(IAppDbContext db, IEffectiveFormService forms, IPalletService pallets)
    {
        _db = db;
        _forms = forms;
        _pallets = pallets;
    }

    public async Task<Result<InspectionResponse>> CreateAsync(Guid userId, CreateInspectionRequest request)
    {
        var type = await _db.Set<InspectionType>().AsNoTracking().FirstOrDefaultAsync(t => t.Id == request.InspectionTypeId);

        if (type is null)
            return Error.NotFound("inspection_type_not_found", "Inspection type not found.");

        if (!type.IsActive)
            return Error.Validation("inspection_type_inactive", "This inspection type is inactive.");

        var product = await _db.Set<Product>().AsNoTracking().FirstOrDefaultAsync(p => p.Id == request.ProductId);

        if (product is null)
            return Error.NotFound("product_not_found", "Product not found.");

        if (!product.IsActive)
            return Error.Validation("product_inactive", "This product is inactive.");

        // formularz dla tego produktu złożony z warstw; od tej chwili inspekcja trzyma jego kopię
        var form = await _forms.GetAsync(type.Id, null, product.Id, CancellationToken.None);

        if (!form.IsSuccess)
            return form.Error!;

        var inspection = new Inspection
        {
            Id = Guid.CreateVersion7(),
            InspectionTypeId = type.Id,
            ProductId = product.Id,
            ControllerId = userId,
            StartedAt = DateTime.UtcNow,
            PurchaseOrder = string.IsNullOrWhiteSpace(request.PurchaseOrder) ? null : request.PurchaseOrder.Trim(),
            // próbka domyślnie z produktu; liczbę kartonów (TU) wpisuje kontroler
            SampleCusPerTu = product.CusPerTu,
            SamplePiecesPerCu = product.PiecesPerCu,
            SampleWeightPerCu = product.WeightPerCu,
            TemplateSnapshot = InspectionSnapshot.Serialize(form.Value!)
        };

        _db.Set<Inspection>().Add(inspection);
        await _db.SaveChangesAsync();

        return await BuildResponseAsync(inspection, CancellationToken.None);
    }

    public async Task<Result<InspectionResponse>> GetAsync(Guid id, CancellationToken ct)
    {
        var inspection = await _db.Set<Inspection>().AsNoTracking().FirstOrDefaultAsync(i => i.Id == id, ct);

        if (inspection is null)
            return Error.NotFound("inspection_not_found", "Inspection not found.");

        return await BuildResponseAsync(inspection, ct);
    }

    public async Task<Result<List<InspectionSummary>>> ListAsync(InspectionFilter filter, Guid userId, CancellationToken ct)
    {
        var query = _db.Set<Inspection>().AsNoTracking();

        if (filter.ProductId is not null)
            query = query.Where(i => i.ProductId == filter.ProductId);

        if (filter.InspectionTypeId is not null)
            query = query.Where(i => i.InspectionTypeId == filter.InspectionTypeId);

        if (filter.Status is not null)
            query = query.Where(i => i.Status == filter.Status);

        if (filter.OnlyMine)
            query = query.Where(i => i.ControllerId == userId);

        // najnowsze pierwsze; lista nie jest stronicowana, więc jest ograniczona
        return await (
            from i in query
            join t in _db.Set<InspectionType>() on i.InspectionTypeId equals t.Id
            join p in _db.Set<Product>() on i.ProductId equals p.Id
            join u in _db.Set<User>() on i.ControllerId equals u.Id
            orderby i.StartedAt descending
            select new InspectionSummary(
                i.Id, i.InspectionTypeId, t.Name, i.ProductId, p.Name, i.ControllerId, u.FirstName + " " + u.LastName,
                i.Status, i.Result, i.StartedAt, i.CompletedAt, i.PurchaseOrder))
            .Take(200)
            .ToListAsync(ct);
    }

    public async Task<Result<InspectionResponse>> SaveAsync(Guid id, Guid userId, bool isHead, SaveInspectionRequest request)
    {
        var inspection = await _db.Set<Inspection>().FirstOrDefaultAsync(i => i.Id == id);

        var error = InspectionAccess.CheckEditable(inspection, userId, isHead);
        if (error is not null)
            return error;

        var form = InspectionSnapshot.Deserialize(inspection!.TemplateSnapshot);
        var answers = request.Answers ?? [];
        var remarks = request.Remarks ?? [];

        var fieldIds = form.Modules.SelectMany(m => m.Fields.Select(f => f.Id)).ToHashSet();
        var sourceIds = form.Modules.SelectMany(m => m.Defects.Select(g => g.Id)).Concat(fieldIds).ToHashSet();

        if (answers.Any(a => !fieldIds.Contains(a.FieldId)))
            return Error.Validation("answer_field_unknown", "An answer refers to a field that is not in this inspection's form.");

        if (remarks.Any(r => r.FieldId is not null && !sourceIds.Contains(r.FieldId.Value)))
            return Error.Validation("remark_field_unknown", "A remark refers to a field or defect group that is not in this inspection's form.");

        var defectIds = remarks.Select(r => r.DefectTypeId).Distinct().ToList();
        var knownDefects = await _db.Set<DefectType>().Where(d => defectIds.Contains(d.Id) && d.IsActive).CountAsync();

        if (knownDefects != defectIds.Count)
            return Error.Validation("defect_type_not_found", "A remark refers to a defect type that does not exist or is inactive.");

        inspection.PurchaseOrder = string.IsNullOrWhiteSpace(request.PurchaseOrder) ? null : request.PurchaseOrder.Trim();
        inspection.Comment = string.IsNullOrWhiteSpace(request.Comment) ? null : request.Comment.Trim();
        inspection.SampleTu = request.SampleTu;
        inspection.SampleCusPerTu = request.SampleCusPerTu;
        inspection.SamplePiecesPerCu = request.SamplePiecesPerCu;
        inspection.SampleWeightPerCu = request.SampleWeightPerCu;

        await RemoveContentAsync(id);

        foreach (var answer in answers)
        {
            var entity = new InspectionAnswer
            {
                Id = Guid.CreateVersion7(),
                InspectionId = id,
                FieldId = answer.FieldId,
                ValueText = string.IsNullOrWhiteSpace(answer.ValueText) ? null : answer.ValueText.Trim()
            };

            _db.Set<InspectionAnswer>().Add(entity);

            foreach (var measurement in answer.Measurements ?? [])
            {
                _db.Set<InspectionMeasurement>().Add(new InspectionMeasurement
                {
                    AnswerId = entity.Id,
                    SeriesIndex = measurement.SeriesIndex,
                    Value = measurement.Value
                });
            }
        }

        foreach (var remark in remarks)
        {
            _db.Set<InspectionRemark>().Add(new InspectionRemark
            {
                InspectionId = id,
                DefectTypeId = remark.DefectTypeId,
                FieldId = remark.FieldId,
                Mode = remark.Mode,
                RawValue = remark.RawValue
            });
        }

        // usterki z przekroczonych norm pomiarów; ręcznie dodana ta sama usterka ma pierwszeństwo
        var manualDefectIds = remarks.Select(r => r.DefectTypeId).ToHashSet();
        var measurementsByField = answers.ToDictionary(
            a => a.FieldId,
            a => (a.Measurements ?? []).Select(m => m.Value).ToList());

        foreach (var auto in AutoRemarks.Find(form, measurementsByField).Where(a => !manualDefectIds.Contains(a.DefectTypeId)))
        {
            _db.Set<InspectionRemark>().Add(new InspectionRemark
            {
                InspectionId = id,
                DefectTypeId = auto.DefectTypeId,
                FieldId = auto.FieldId,
                // brak wielkości usterki: sama obecność (przy tolerancji 0 oznacza to odrzucenie)
                Mode = RemarkMode.Presence,
                RawValue = 0,
                IsAuto = true
            });
        }

        foreach (var number in PalletNumbers.Normalize(request.Pallets))
            _db.Set<InspectionPallet>().Add(new InspectionPallet { Id = Guid.CreateVersion7(), InspectionId = id, PalletNumber = number });

        await _db.SaveChangesAsync();

        return await BuildResponseAsync(inspection, CancellationToken.None);
    }

    public async Task<Result<InspectionResponse>> CompleteAsync(Guid id, Guid userId, bool isHead, CompleteInspectionRequest request)
    {
        var inspection = await _db.Set<Inspection>().FirstOrDefaultAsync(i => i.Id == id);

        var error = InspectionAccess.CheckEditable(inspection, userId, isHead);
        if (error is not null)
            return error;

        var type = await _db.Set<InspectionType>().AsNoTracking().FirstAsync(t => t.Id == inspection!.InspectionTypeId);

        var reasonError = CheckFinishReason(type, request.FinishReason);
        if (reasonError is not null)
            return reasonError;

        // typ z automatycznym przyjęciem sam ustawia wynik, w pozostałych wynik wybiera kontroler
        InspectionResult result;

        if (type.AutoAccept)
            result = InspectionResult.Accepted;
        else if (request.Result is null)
            return Error.Validation("result_required", "Choose the inspection result.");
        else
            result = request.Result.Value;

        var form = InspectionSnapshot.Deserialize(inspection!.TemplateSnapshot);

        var answers = await _db.Set<InspectionAnswer>().AsNoTracking().Where(a => a.InspectionId == id).ToListAsync();
        var answerIds = answers.Select(a => a.Id).ToList();
        var measuredAnswerIds = await _db.Set<InspectionMeasurement>().AsNoTracking()
            .Where(m => answerIds.Contains(m.AnswerId))
            .Select(m => m.AnswerId)
            .Distinct()
            .ToListAsync();

        // odpowiedź to niepusty tekst albo choć jeden pomiar
        var answeredFieldIds = answers
            .Where(a => !string.IsNullOrWhiteSpace(a.ValueText) || measuredAnswerIds.Contains(a.Id))
            .Select(a => a.FieldId)
            .ToHashSet();

        inspection.MissingRequired = MissingRequiredFields.Find(form, answeredFieldIds);
        inspection.Status = InspectionStatus.Completed;
        inspection.Result = result;
        inspection.CompletedAt = DateTime.UtcNow;
        inspection.FinishReason = string.IsNullOrWhiteSpace(request.FinishReason) ? null : request.FinishReason.Trim();

        await _db.SaveChangesAsync();

        return await BuildResponseAsync(inspection, CancellationToken.None);
    }

    public async Task<Result> CancelAsync(Guid id, Guid userId, bool isHead)
    {
        var inspection = await _db.Set<Inspection>().FirstOrDefaultAsync(i => i.Id == id);

        var error = InspectionAccess.CheckEditable(inspection, userId, isHead);
        if (error is not null)
            return error;

        inspection!.Status = InspectionStatus.Cancelled;

        await _db.SaveChangesAsync();

        return Result.Success();
    }

    // Usuwanie jest miękkie: odpowiedzi, pomiary i uwagi zostają w bazie i znikają razem z inspekcją (zapytania o nie
    // zaczynają się od inspekcji), a po przywróceniu wracają. Kto i kiedy usunął trafi do AuditLogs, gdy ta tabela powstanie.
    public async Task<Result> DeleteAsync(Guid id, Guid userId, bool isHead)
    {
        var inspection = await _db.Set<Inspection>().FirstOrDefaultAsync(i => i.Id == id);

        if (inspection is null)
            return Error.NotFound("inspection_not_found", "Inspection not found.");

        if (!InspectionAccess.CanManage(inspection, userId, isHead))
            return Error.Forbidden("inspection_forbidden", "Only the controller who made the inspection or a Head can do that.");

        inspection.SoftDelete(DateTime.UtcNow);

        await _db.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, Guid userId, bool isHead)
    {
        var inspection = await _db.Set<Inspection>().IgnoreQueryFilters().FirstOrDefaultAsync(i => i.Id == id && i.DeletedAt != null);

        if (inspection is null)
            return Error.NotFound("inspection_not_found", "Deleted inspection not found.");

        if (!InspectionAccess.CanManage(inspection, userId, isHead))
            return Error.Forbidden("inspection_forbidden", "Only the controller who made the inspection or a Head can do that.");

        inspection.Restore();

        await _db.SaveChangesAsync();

        return Result.Success();
    }

    // Powód zakończenia: wymagany, opcjonalny albo niedozwolony, zależnie od typu; zawsze z listy typu.
    private static Error? CheckFinishReason(InspectionType type, string? reason)
    {
        var given = !string.IsNullOrWhiteSpace(reason);

        if (type.ReasonMode == ReasonMode.None)
            return given ? Error.Validation("finish_reason_not_allowed", "This inspection type has no finish reasons.") : null;

        if (!given)
            return type.ReasonMode == ReasonMode.Required
                ? Error.Validation("finish_reason_required", "Choose the finish reason.")
                : null;

        return type.Reasons.Contains(reason!.Trim())
            ? null
            : Error.Validation("finish_reason_invalid", "The finish reason is not on this inspection type's list.");
    }

    // Szkic przed zapisem: usuwa poprzednie odpowiedzi, pomiary, uwagi i palety (to stan roboczy, nie historia).
    private async Task RemoveContentAsync(Guid inspectionId)
    {
        var oldAnswers = await _db.Set<InspectionAnswer>().Where(a => a.InspectionId == inspectionId).ToListAsync();
        var oldAnswerIds = oldAnswers.Select(a => a.Id).ToList();

        _db.Set<InspectionMeasurement>().RemoveRange(
            await _db.Set<InspectionMeasurement>().Where(m => oldAnswerIds.Contains(m.AnswerId)).ToListAsync());
        _db.Set<InspectionAnswer>().RemoveRange(oldAnswers);
        _db.Set<InspectionRemark>().RemoveRange(
            await _db.Set<InspectionRemark>().Where(r => r.InspectionId == inspectionId).ToListAsync());
        _db.Set<InspectionPallet>().RemoveRange(
            await _db.Set<InspectionPallet>().Where(p => p.InspectionId == inspectionId).ToListAsync());
    }

    private async Task<InspectionResponse> BuildResponseAsync(Inspection i, CancellationToken ct)
    {
        var typeName = await _db.Set<InspectionType>().AsNoTracking().Where(t => t.Id == i.InspectionTypeId).Select(t => t.Name).FirstOrDefaultAsync(ct);
        var productName = await _db.Set<Product>().AsNoTracking().Where(p => p.Id == i.ProductId).Select(p => p.Name).FirstOrDefaultAsync(ct);

        var controllerName = await _db.Set<User>().AsNoTracking()
            .Where(u => u.Id == i.ControllerId)
            .Select(u => u.FirstName + " " + u.LastName)
            .FirstOrDefaultAsync(ct);

        var answers = await _db.Set<InspectionAnswer>().AsNoTracking()
            .Where(a => a.InspectionId == i.Id)
            .OrderBy(a => a.CreatedAt)
            .ToListAsync(ct);

        var answerIds = answers.Select(a => a.Id).ToList();
        var measurements = await _db.Set<InspectionMeasurement>().AsNoTracking()
            .Where(m => answerIds.Contains(m.AnswerId))
            .OrderBy(m => m.SeriesIndex)
            .ToListAsync(ct);

        var remarks = await _db.Set<InspectionRemark>().AsNoTracking()
            .Where(r => r.InspectionId == i.Id)
            .OrderBy(r => r.CreatedAt)
            .ToListAsync(ct);

        var pallets = await _db.Set<InspectionPallet>().AsNoTracking()
            .Where(p => p.InspectionId == i.Id)
            .OrderBy(p => p.CreatedAt)
            .Select(p => p.PalletNumber)
            .ToListAsync(ct);

        var duplicates = await _pallets.FindDuplicatesAsync(pallets, i.Id, ct);

        var photos = await _db.Set<InspectionPhoto>().AsNoTracking()
            .Where(p => p.InspectionId == i.Id)
            .OrderBy(p => p.TakenAt)
            .ToListAsync(ct);

        return new InspectionResponse(
            i.Id, i.InspectionTypeId, typeName ?? "", i.ProductId, productName ?? "", i.ControllerId, controllerName ?? "",
            i.Status, i.Result, i.StartedAt, i.CompletedAt, i.PurchaseOrder, i.Comment, i.IsReference,
            i.SampleTu, i.SampleCusPerTu, i.SamplePiecesPerCu, i.SampleWeightPerCu, i.FinishReason, i.MissingRequired,
            InspectionSnapshot.Deserialize(i.TemplateSnapshot),
            answers.Select(a => new AnswerResponse(
                a.FieldId, a.ValueText,
                measurements.Where(m => m.AnswerId == a.Id).Select(m => new MeasurementResponse(m.SeriesIndex, m.Value)).ToList())).ToList(),
            remarks.Select(r => new RemarkResponse(
                r.Id, r.DefectTypeId, r.FieldId, r.Mode, r.RawValue, r.IsAuto,
                RemarkPercent.Calculate(r.Mode, r.RawValue, i.SampleTu, i.SampleCusPerTu, i.SamplePiecesPerCu, i.SampleWeightPerCu))).ToList(),
            pallets,
            duplicates.Value!,
            photos.Select(InspectionPhotoService.ToResponse).ToList());
    }
}
