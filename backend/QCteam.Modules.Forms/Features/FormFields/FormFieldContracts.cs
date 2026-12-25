using QCteam.Modules.Forms.Domain;

namespace QCteam.Modules.Forms.Features.FormFields;

public record FormFieldRequest(
    FieldType Type,
    string Label,
    string? HelperText,
    bool Required,
    int SortOrder,
    int MeasurementCount,
    MeasureBasis? MeasureBasis,
    decimal? Min,
    decimal? Max,
    Guid? DefectBelowId,
    Guid? DefectAboveId,
    Guid? DefectMismatchId,
    Guid? SpecificationId,
    string? SpecName,
    Guid? DictionaryId,
    bool AllowPhotos,
    string? Key);

public record FormFieldResponse(
    Guid Id,
    Guid ModuleId,
    FieldType Type,
    string Label,
    string? HelperText,
    bool Required,
    int SortOrder,
    int MeasurementCount,
    MeasureBasis? MeasureBasis,
    decimal? Min,
    decimal? Max,
    Guid? DefectBelowId,
    Guid? DefectAboveId,
    Guid? DefectMismatchId,
    Guid? SpecificationId,
    string? SpecName,
    Guid? DictionaryId,
    bool AllowPhotos,
    string? Key,
    bool IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    // Jednostka normy; wypełniana tylko w formularzu złożonym dla produktu, razem z Min i Max z normy
    string? SpecUnit = null);
