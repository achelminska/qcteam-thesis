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
    Guid? SpecificationId,
    string? SpecName,
    Guid? DictionaryId,
    bool AllowPhotos);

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
    Guid? SpecificationId,
    string? SpecName,
    Guid? DictionaryId,
    bool AllowPhotos,
    bool IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt);
