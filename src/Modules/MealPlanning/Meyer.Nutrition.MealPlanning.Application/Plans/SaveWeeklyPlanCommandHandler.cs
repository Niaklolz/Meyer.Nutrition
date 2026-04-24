namespace Meyer.Nutrition.MealPlanning.Application.Plans;

public sealed class SaveWeeklyPlanCommandHandler(IWeeklyPlanRepository plans)
    : ICommandHandler<SaveWeeklyPlanCommand, Guid>
{
    public async Task<Guid> Handle(SaveWeeklyPlanCommand request, CancellationToken cancellationToken)
    {
        var slots = request.Meals
            .Select(m => new MealSlot(m.DayIndex, m.MealType, m.FoodName, m.Calories))
            .ToList();

        var plan = WeeklyPlan.Create(request.AthleteUserId, request.WeekStart, slots);
        await plans.AddAsync(plan, cancellationToken);
        return plan.Id;
    }
}
