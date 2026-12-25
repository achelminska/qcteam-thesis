using System.Text.Json.Serialization;

namespace QCteam.Modules.Forms.Domain;

// Warstwa szablonu: dla wszystkich produktów (Global), dla kategorii albo dla jednego produktu.
// W API i w bazie zapisywane jako tekst.
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum FormTemplateScope
{
    Global,
    Category,
    Product
}
