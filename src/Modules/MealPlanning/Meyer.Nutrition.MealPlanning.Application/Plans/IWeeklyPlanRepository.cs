namespace Meyer.Nutrition.MealPlanning.Application.Plans;

public interface IWeeklyPlanRepository
{
    Task AddAsync(WeeklyPlan plan, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<WeeklyPlan>> ListForAthleteAsync(string athleteUserId, CancellationToken cancellationToken = default);
}
