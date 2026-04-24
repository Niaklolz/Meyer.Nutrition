namespace Meyer.Nutrition.FoodDatabase.Application.Foods;

public sealed record ImportFoodsFromOpenFoodFactsCommand(string SearchTerms, int PageSize = 5)
    : ICommand<ImportFoodsResult>;

public sealed record ImportFoodsResult(int Imported, int Skipped);
