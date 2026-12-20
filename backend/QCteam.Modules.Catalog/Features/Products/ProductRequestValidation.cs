using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Products;

// Proste sprawdzenia formatu żądania, wspólne dla Create i Update (żeby nie kopiować ich do dwóch handlerów).
// Zwraca pierwszy znaleziony błąd albo null, gdy żądanie jest poprawne.
internal static class ProductRequestValidation
{
    public static Error? Check(ProductRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.ArticleId))
            return Error.Validation("article_id_required", "Article ID is required.");

        if (request.ArticleId.Length > 50)
            return Error.Validation("article_id_too_long", "Article ID can be at most 50 characters long.");

        if (string.IsNullOrWhiteSpace(request.Name))
            return Error.Validation("name_required", "Product name is required.");

        if (request.Name.Length > 200)
            return Error.Validation("name_too_long", "Name can be at most 200 characters long.");

        if (request.CategoryId == Guid.Empty)
            return Error.Validation("category_required", "Category is required.");

        if (request.BarcodeCu?.Length > 50 || request.BarcodeTu?.Length > 50)
            return Error.Validation("barcode_too_long", "Barcode can be at most 50 characters long.");

        if (request.CusPerTu <= 0 || request.PiecesPerCu <= 0 || request.WeightPerCu <= 0)
            return Error.Validation("quantity_invalid", "Quantities and weight must be greater than zero.");

        if (!string.IsNullOrWhiteSpace(request.ConsumerAppUrl))
        {
            if (request.ConsumerAppUrl.Length > 500)
                return Error.Validation("consumer_app_url_too_long", "Link can be at most 500 characters long.");

            var isValidUrl = Uri.TryCreate(request.ConsumerAppUrl, UriKind.Absolute, out var uri)
                             && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);

            if (!isValidUrl)
                return Error.Validation("consumer_app_url_invalid", "The consumer app link is invalid.");
        }

        return null;
    }
}
