using Meyer.Nutrition.MealPlanning.Application.Plans;
using Meyer.Nutrition.MealPlanning.Domain.Plans;

namespace Meyer.Nutrition.MealPlanning.Tests.Application;

public sealed class FakeWeeklyPlanRepository : IWeeklyPlanRepository
{
    private readonly List<WeeklyPlan> _plans = [];

    public Task AddAsync(WeeklyPlan plan, CancellationToken cancellationToken = default)
    {
        _plans.Add(plan);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<WeeklyPlan>> ListForAthleteAsync(
        string athleteUserId,
        CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<WeeklyPlan>>(_plans.Where(p => p.AthleteUserId == athleteUserId).ToList());
}
