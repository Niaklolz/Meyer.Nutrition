namespace Meyer.Nutrition.FoodDatabase.Application.Foods;

public sealed record GetFoodListQuery : IQuery<IReadOnlyList<FoodListItemDto>>;
