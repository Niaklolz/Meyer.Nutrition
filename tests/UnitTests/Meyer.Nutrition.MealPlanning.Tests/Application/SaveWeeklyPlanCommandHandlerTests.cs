using FluentAssertions;
using Meyer.Nutrition.MealPlanning.Application.Plans;
using Meyer.Nutrition.MealPlanning.Domain.Meals;

namespace Meyer.Nutrition.MealPlanning.Tests.Application;

public sealed class SaveWeeklyPlanCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldPersistPlan()
    {
        var repo = new FakeWeeklyPlanRepository();
        var handler = new SaveWeeklyPlanCommandHandler(repo);

        var id = await handler.Handle(
            new SaveWeeklyPlanCommand(
                "athlete-1",
                new DateOnly(2026, 4, 20),
                new[]
                {
                    new MealSlotInput(0, MealType.Breakfast, "Oats", 400m)
                }),
            CancellationToken.None);

        id.Should().NotBeEmpty();
    }
}
