namespace Meyer.Nutrition.FoodDatabase.Application.Foods;

public sealed record FoodListItemDto(
    Guid Id,
    string Name,
    FoodSource Source,
    decimal Calories,
    decimal ProteinsG,
    decimal CarbsG,
    decimal FatsG,
    decimal FiberG,
    decimal ServingValueG);
