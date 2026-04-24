namespace Meyer.Nutrition.MealPlanning.Application.Plans;

public sealed record WeeklyPlanSummaryDto(Guid Id, DateOnly WeekStart, decimal TotalCalories, int MealCount);
