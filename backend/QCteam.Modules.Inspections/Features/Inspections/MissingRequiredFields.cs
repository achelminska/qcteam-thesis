using QCteam.Modules.Forms.Domain;
using QCteam.Modules.Forms.Features.EffectiveForms;

namespace QCteam.Modules.Inspections.Features.Inspections;

// Które pola wymagane z migawki formularza nie mają odpowiedzi w chwili zakończenia.
public static class MissingRequiredFields
{
    // Nagłówek produktu nie ma odpowiedzi. Zdjęcia i palety mają osobne tabele, których jeszcze nie ma,
    // więc nie da się stwierdzić ich braku i nie wchodzą do listy.
    private static bool NeedsAnswer(FieldType type) => type is not (FieldType.ProductInfo or FieldType.Photos or FieldType.Pallet);

    public static List<Guid> Find(EffectiveFormResponse form, ISet<Guid> answeredFieldIds) =>
        form.Modules
            .SelectMany(m => m.Fields)
            .Where(f => f.Required && NeedsAnswer(f.Type) && !answeredFieldIds.Contains(f.Id))
            .Select(f => f.Id)
            .ToList();
}
