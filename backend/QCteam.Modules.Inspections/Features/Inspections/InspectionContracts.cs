using QCteam.Modules.Forms.Features.EffectiveForms;
using QCteam.Modules.Inspections.Domain;
using QCteam.Modules.Inspections.Features.Pallets;
using QCteam.Modules.Inspections.Features.Photos;

namespace QCteam.Modules.Inspections.Features.Inspections;

// Rozpoczęcie inspekcji: formularz składa się z warstw dla tego produktu i zostaje zapisany jako migawka.
public record CreateInspectionRequest(Guid InspectionTypeId, Guid ProductId, string? PurchaseOrder = null);

public record MeasurementRequest(int SeriesIndex, decimal Value);

// Odpowiedź na pole z migawki: tekst (wybór, data, tekst, bloki systemowe) i/albo seria pomiarów.
public record AnswerRequest(Guid FieldId, string? ValueText, List<MeasurementRequest>? Measurements = null);

public record RemarkRequest(Guid DefectTypeId, Guid? FieldId, RemarkMode Mode, decimal RawValue);

// Zapis szkicu: cała zawartość inspekcji naraz (odpowiedzi i uwagi zastępują poprzednie).
public record SaveInspectionRequest(
    string? PurchaseOrder,
    string? Comment,
    int? SampleTu,
    int? SampleCusPerTu,
    int? SamplePiecesPerCu,
    decimal? SampleWeightPerCu,
    List<AnswerRequest>? Answers = null,
    List<RemarkRequest>? Remarks = null,
    // numery palet (zastępują poprzednie); wielkość liter i spacje porządkuje PalletNumbers.Normalize
    List<string>? Pallets = null);

// Zakończenie szkicu. Result jest wymagany, chyba że typ inspekcji przyjmuje automatycznie.
public record CompleteInspectionRequest(InspectionResult? Result, string? FinishReason);

public record InspectionFilter(Guid? ProductId, Guid? InspectionTypeId, InspectionStatus? Status, bool OnlyMine);

public record InspectionSummary(
    Guid Id,
    Guid InspectionTypeId,
    string InspectionTypeName,
    Guid ProductId,
    string ProductName,
    Guid ControllerId,
    string ControllerName,
    InspectionStatus Status,
    InspectionResult? Result,
    DateTime StartedAt,
    DateTime? CompletedAt,
    string? PurchaseOrder);

public record MeasurementResponse(int SeriesIndex, decimal Value);

public record AnswerResponse(Guid FieldId, string? ValueText, List<MeasurementResponse> Measurements);

// Percent to udział usterki w próbce wyliczony z trybu uwagi (RemarkPercent).
public record RemarkResponse(Guid Id, Guid DefectTypeId, Guid? FieldId, RemarkMode Mode, decimal RawValue, bool IsAuto, decimal Percent);

public record InspectionResponse(
    Guid Id,
    Guid InspectionTypeId,
    string InspectionTypeName,
    Guid ProductId,
    string ProductName,
    Guid ControllerId,
    string ControllerName,
    InspectionStatus Status,
    InspectionResult? Result,
    DateTime StartedAt,
    DateTime? CompletedAt,
    string? PurchaseOrder,
    string? Comment,
    bool IsReference,
    int? SampleTu,
    int? SampleCusPerTu,
    int? SamplePiecesPerCu,
    decimal? SampleWeightPerCu,
    string? FinishReason,
    List<Guid> MissingRequired,
    EffectiveFormResponse Form,
    List<AnswerResponse> Answers,
    List<RemarkResponse> Remarks,
    List<string> Pallets,
    // palety, które były już w innych inspekcjach (ostrzeżenie, nie blokuje zapisu ani zakończenia)
    List<PalletDuplicate> PalletDuplicates,
    List<InspectionPhotoResponse> Photos);
