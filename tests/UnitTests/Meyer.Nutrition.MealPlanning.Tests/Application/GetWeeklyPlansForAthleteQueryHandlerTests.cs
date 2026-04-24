using FluentAssertions;
using Meyer.Nutrition.MealPlanning.Application.Plans;
using Meyer.Nutrition.MealPlanning.Domain.Meals;
using Meyer.Nutrition.MealPlanning.Domain.Plans;

namespace Meyer.Nutrition.MealPlanning.Tests.Application;

public sealed class GetWeeklyPlansForAthleteQueryHandlerTests
{
    [Fact]
    public async Task Handle_ShouldReturnSummariesOrderedByWeek()
    {
        var repo = new FakeWeeklyPlanRepository();
        await repo.AddAsync(
            WeeklyPlan.Create(
                "athlete-1",
                new DateOnly(2026, 4, 13),
                new[] { new MealSlot(0, MealType.Breakfast, "Eggs", 300m) }),
            CancellationToken.None);
        await repo.AddAsync(
            WeeklyPlan.Create(
                "athlete-1",
                new DateOnly(2026, 4, 20),
                new[] { new MealSlot(0, MealType.Breakfast, "Oats", 400m) }),
            CancellationToken.None);

        var handler = new GetWeeklyPlansForAthleteQueryHandler(repo);
        var list = await handler.Handle(new GetWeeklyPlansForAthleteQuery("athlete-1"), CancellationToken.None);

        list.Should().HaveCount(2);
        list[0].WeekStart.Should().Be(new DateOnly(2026, 4, 20));
    }
}
