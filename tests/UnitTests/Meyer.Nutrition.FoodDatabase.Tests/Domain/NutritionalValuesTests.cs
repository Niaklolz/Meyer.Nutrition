using FluentAssertions;
using Meyer.Nutrition.FoodDatabase.Domain.Foods;

namespace Meyer.Nutrition.FoodDatabase.Tests.Domain;

public sealed class NutritionalValuesTests
{
    [Fact]
    public void Per100Grams_WithValidValues_ShouldCreate()
    {
        var n = NutritionalValues.Per100Grams(250m, 10m, 30m, 5m, 2m);

        n.Calories.Should().Be(250m);
        n.ProteinsG.Should().Be(10m);
        n.CarbsG.Should().Be(30m);
        n.FatsG.Should().Be(5m);
        n.FiberG.Should().Be(2m);
    }

    [Theory]
    [InlineData(-1, 0, 0, 0, 0, "calories")]
    [InlineData(0, -0.1, 0, 0, 0, "proteinsG")]
    [InlineData(0, 0, -1, 0, 0, "carbsG")]
    [InlineData(0, 0, 0, -1, 0, "fatsG")]
    [InlineData(0, 0, 0, 0, -1, "fiberG")]
    public void Per100Grams_WithNegativeComponent_ShouldThrow(
        decimal kcal,
        decimal p,
        decimal c,
        decimal f,
        decimal fiber,
        string expectedParam)
    {
        var act = () => NutritionalValues.Per100Grams(kcal, p, c, f, fiber);

        act.Should().Throw<ArgumentOutOfRangeException>().Which.ParamName.Should().Be(expectedParam);
    }
}
