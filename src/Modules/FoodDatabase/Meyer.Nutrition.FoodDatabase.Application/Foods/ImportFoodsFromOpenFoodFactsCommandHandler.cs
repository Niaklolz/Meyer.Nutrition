namespace Meyer.Nutrition.FoodDatabase.Application.Foods;

public sealed class ImportFoodsFromOpenFoodFactsCommandHandler(
    IFoodRepository foods,
    IOpenFoodFactsSearchClient openFoodFacts)
    : ICommandHandler<ImportFoodsFromOpenFoodFactsCommand, ImportFoodsResult>
{
    public async Task<ImportFoodsResult> Handle(
        ImportFoodsFromOpenFoodFactsCommand request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.SearchTerms))
            throw new ArgumentException("Search terms cannot be empty.", nameof(request));

        var products = await openFoodFacts.SearchAsync(
            request.SearchTerms.Trim(),
            Math.Clamp(request.PageSize, 1, 20),
            cancellationToken);

        var imported = 0;
        var skipped = 0;

        foreach (var p in products)
        {
            if (string.IsNullOrWhiteSpace(p.Name))
            {
                skipped++;
                continue;
            }

            if (await foods.ExistsWithNameAsync(p.Name, cancellationToken))
            {
                skipped++;
                continue;
            }

            var kcal = p.EnergyKcalPer100g ?? 0m;
            var prot = p.ProteinsG ?? 0m;
            var carbs = p.CarbsG ?? 0m;
            var fats = p.FatsG ?? 0m;
            var fiber = p.FiberG ?? 0m;

            var nutrition = NutritionalValues.Per100Grams(kcal, prot, carbs, fats, fiber);
            var serving = Serving.Grams(100m);
            var food = Food.FromOpenFoodFacts(p.Name.Trim(), nutrition, serving);
            await foods.AddAsync(food, cancellationToken);
            imported++;
        }

        return new ImportFoodsResult(imported, skipped);
    }
}
