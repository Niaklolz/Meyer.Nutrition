using System.Text.Json;

namespace Meyer.Nutrition.MealPlanning.Infrastructure.Persistence;

public sealed class WeeklyPlanRepository(MealPlanningDbContext db) : IWeeklyPlanRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    public async Task AddAsync(WeeklyPlan plan, CancellationToken cancellationToken = default)
    {
        var json = JsonSerializer.Serialize(plan.Meals.Select(ToJson).ToList(), JsonOptions);
        db.WeeklyPlans.Add(new WeeklyPlanData
        {
            Id = plan.Id,
            AthleteUserId = plan.AthleteUserId,
            WeekStart = plan.WeekStart,
            MealsJson = json
        });

        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<WeeklyPlan>> ListForAthleteAsync(
        string athleteUserId,
        CancellationToken cancellationToken = default)
    {
        var rows = await db.WeeklyPlans.AsNoTracking()
            .Where(x => x.AthleteUserId == athleteUserId)
            .OrderByDescending(x => x.WeekStart)
            .ToListAsync(cancellationToken);

        return rows.Select(ToDomain).ToList();
    }

    private static MealSlotJson ToJson(MealSlot slot) =>
        new()
        {
            DayIndex = slot.DayIndex,
            MealType = slot.MealType,
            FoodName = slot.FoodName,
            Calories = slot.Calories
        };

    private static WeeklyPlan ToDomain(WeeklyPlanData row)
    {
        var slots = JsonSerializer.Deserialize<List<MealSlotJson>>(row.MealsJson, JsonOptions) ?? [];
        var meals = slots.Select(s => new MealSlot(s.DayIndex, s.MealType, s.FoodName, s.Calories)).ToList();
        return new WeeklyPlan(row.Id, row.AthleteUserId, row.WeekStart, meals);
    }
}
