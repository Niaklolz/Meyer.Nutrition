using Meyer.Nutrition.MealPlanning.Domain.Meals;

namespace Meyer.Nutrition.MealPlanning.Domain.Plans;

public sealed class WeeklyPlan : AggregateRoot
{
    private readonly List<MealSlot> _meals = [];

    public Guid Id { get; }
    public string AthleteUserId { get; }
    public DateOnly WeekStart { get; }

    public IReadOnlyList<MealSlot> Meals => _meals;

    public WeeklyPlan(Guid id, string athleteUserId, DateOnly weekStart, IEnumerable<MealSlot> meals)
    {
        if (string.IsNullOrWhiteSpace(athleteUserId))
            throw new ArgumentException("Athlete user id cannot be empty.", nameof(athleteUserId));

        Id = id;
        AthleteUserId = athleteUserId.Trim();
        WeekStart = weekStart;
        _meals.AddRange(meals);
    }

    public static WeeklyPlan Create(string athleteUserId, DateOnly weekStart, IEnumerable<MealSlot> meals) =>
        new(Guid.NewGuid(), athleteUserId, weekStart, meals);
}
