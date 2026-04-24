namespace Meyer.Nutrition.MealPlanning.Application.Plans;

public sealed class GetWeeklyPlansForAthleteQueryHandler(IWeeklyPlanRepository plans)
    : IQueryHandler<GetWeeklyPlansForAthleteQuery, IReadOnlyList<WeeklyPlanSummaryDto>>
{
    public async Task<IReadOnlyList<WeeklyPlanSummaryDto>> Handle(
        GetWeeklyPlansForAthleteQuery request,
        CancellationToken cancellationToken)
    {
        var list = await plans.ListForAthleteAsync(request.AthleteUserId, cancellationToken);
        return list
            .OrderByDescending(p => p.WeekStart)
            .Select(p => new WeeklyPlanSummaryDto(
                p.Id,
                p.WeekStart,
                p.Meals.Sum(m => m.Calories),
                p.Meals.Count))
            .ToList();
    }
}
