namespace Meyer.Nutrition.MealPlanning.Application.Plans;

public sealed record MealSlotInput(int DayIndex, MealType MealType, string FoodName, decimal Calories);

public sealed record SaveWeeklyPlanCommand(string AthleteUserId, DateOnly WeekStart, IReadOnlyList<MealSlotInput> Meals)
    : ICommand<Guid>;
