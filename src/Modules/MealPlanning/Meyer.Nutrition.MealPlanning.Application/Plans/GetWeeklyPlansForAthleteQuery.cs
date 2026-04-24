namespace Meyer.Nutrition.MealPlanning.Application.Plans;

public sealed record GetWeeklyPlansForAthleteQuery(string AthleteUserId) : IQuery<IReadOnlyList<WeeklyPlanSummaryDto>>;
