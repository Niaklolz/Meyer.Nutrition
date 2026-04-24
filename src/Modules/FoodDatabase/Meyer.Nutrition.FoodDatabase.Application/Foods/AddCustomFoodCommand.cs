namespace Meyer.Nutrition.FoodDatabase.Application.Foods;

public sealed record AddCustomFoodCommand(
    string Name,
    decimal Calories,
    decimal ProteinsG,
    decimal CarbsG,
    decimal FatsG,
    decimal FiberG,
    decimal ServingGrams) : ICommand<Guid>;
