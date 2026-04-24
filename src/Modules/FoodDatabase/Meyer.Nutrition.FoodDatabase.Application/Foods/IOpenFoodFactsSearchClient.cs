namespace Meyer.Nutrition.FoodDatabase.Application.Foods;

public interface IOpenFoodFactsSearchClient
{
    Task<IReadOnlyList<OpenFoodFactsProduct>> SearchAsync(
        string searchTerms,
        int pageSize,
        CancellationToken cancellationToken = default);
}

public sealed record OpenFoodFactsProduct(string Name, decimal? EnergyKcalPer100g, decimal? ProteinsG, decimal? CarbsG, decimal? FatsG, decimal? FiberG);
