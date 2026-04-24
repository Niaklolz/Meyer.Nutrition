using FluentAssertions;
using Meyer.Nutrition.MealPlanning.Domain.Meals;

namespace Meyer.Nutrition.MealPlanning.Tests.Domain;

public sealed class MealSlotTests
{
    [Fact]
    public void Constructor_WithInvalidDay_ShouldThrow()
    {
        var act = () => new MealSlot(7, MealType.Breakfast, "Eggs", 200m);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }
}
