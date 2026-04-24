using System.Text.Json;

namespace Meyer.Nutrition.FoodDatabase.Infrastructure.Persistence;

public sealed class OpenFoodFactsSearchClient(HttpClient http) : IOpenFoodFactsSearchClient
{
    public async Task<IReadOnlyList<OpenFoodFactsProduct>> SearchAsync(
        string searchTerms,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var uri =
            $"cgi/search.pl?search_terms={Uri.EscapeDataString(searchTerms)}&action=process&json=true&page_size={pageSize}";
        using var response = await http.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        if (!response.IsSuccessStatusCode)
            return [];

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var doc = await JsonDocument.ParseAsync(stream, default, cancellationToken);
        if (!doc.RootElement.TryGetProperty("products", out var products) || products.ValueKind != JsonValueKind.Array)
            return [];

        var list = new List<OpenFoodFactsProduct>();
        foreach (var item in products.EnumerateArray())
        {
            var name = item.TryGetProperty("product_name", out var pn) ? pn.GetString() : null;
            if (string.IsNullOrWhiteSpace(name) && item.TryGetProperty("product_name_en", out var pne))
                name = pne.GetString();

            if (string.IsNullOrWhiteSpace(name))
                continue;

            if (!item.TryGetProperty("nutriments", out var nut) || nut.ValueKind != JsonValueKind.Object)
            {
                list.Add(new OpenFoodFactsProduct(name, null, null, null, null, null));
                continue;
            }

            var kcal = ReadDecimal(nut, "energy-kcal_100g", "energy-kcal_serving");
            var prot = ReadDecimal(nut, "proteins_100g");
            var carbs = ReadDecimal(nut, "carbohydrates_100g");
            var fats = ReadDecimal(nut, "fat_100g");
            var fiber = ReadDecimal(nut, "fiber_100g");

            list.Add(new OpenFoodFactsProduct(name, kcal, prot, carbs, fats, fiber));
        }

        return list;
    }

    private static decimal? ReadDecimal(JsonElement nutriments, params string[] keys)
    {
        foreach (var key in keys)
        {
            if (!nutriments.TryGetProperty(key, out var el))
                continue;
            if (el.ValueKind == JsonValueKind.Number && el.TryGetDecimal(out var d))
                return d;
            if (el.ValueKind == JsonValueKind.String && decimal.TryParse(el.GetString(), out var parsed))
                return parsed;
        }

        return null;
    }
}
