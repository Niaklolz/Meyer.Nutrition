namespace Meyer.Nutrition.MealPlanning.Infrastructure.Persistence;

public sealed class WeeklyPlanData
{
    public Guid Id { get; set; }
    public string AthleteUserId { get; set; } = string.Empty;
    public DateOnly WeekStart { get; set; }
    public string MealsJson { get; set; } = "[]";
}
