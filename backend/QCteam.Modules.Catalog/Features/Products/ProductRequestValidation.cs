using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Products;

// Proste sprawdzenia formatu żądania, wspólne dla Create i Update (żeby nie kopiować ich do dwóch handlerów).
// Zwraca pierwszy znaleziony błąd albo null, gdy żądanie jest poprawne.
internal static class ProductRequestValidation
{
    public static Error? Check(ProductRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.ArticleId))
            return Error.Validation("article_id_required", "Numer artykułu jest wymagany.");

        if (request.ArticleId.Length > 50)
            return Error.Validation("article_id_too_long", "Numer artykułu może mieć maksymalnie 50 znaków.");

        if (string.IsNullOrWhiteSpace(request.Name))
            return Error.Validation("name_required", "Nazwa produktu jest wymagana.");

        if (request.Name.Length > 200)
            return Error.Validation("name_too_long", "Nazwa może mieć maksymalnie 200 znaków.");

        if (request.CategoryId == Guid.Empty)
            return Error.Validation("category_required", "Kategoria jest wymagana.");

        if (request.BarcodeCu?.Length > 50 || request.BarcodeTu?.Length > 50)
            return Error.Validation("barcode_too_long", "Kod kreskowy może mieć maksymalnie 50 znaków.");

        if (request.CusPerTu <= 0 || request.PiecesPerCu <= 0 || request.WeightPerCu <= 0)
            return Error.Validation("quantity_invalid", "Liczby i waga muszą być większe od zera.");

        if (!string.IsNullOrWhiteSpace(request.ConsumerAppUrl))
        {
            if (request.ConsumerAppUrl.Length > 500)
                return Error.Validation("consumer_app_url_too_long", "Link może mieć maksymalnie 500 znaków.");

            var isValidUrl = Uri.TryCreate(request.ConsumerAppUrl, UriKind.Absolute, out var uri)
                             && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);

            if (!isValidUrl)
                return Error.Validation("consumer_app_url_invalid", "Link do aplikacji konsumenckiej jest niepoprawny.");
        }

        return null;
    }
}
