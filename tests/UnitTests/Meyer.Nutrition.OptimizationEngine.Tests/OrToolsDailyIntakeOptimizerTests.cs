using FluentAssertions;
using Meyer.Nutrition.OptimizationEngine.Application.Optimization;

namespace Meyer.Nutrition.OptimizationEngine.Tests;

public sealed class OrToolsDailyIntakeOptimizerTests
{
    private readonly OrToolsDailyIntakeOptimizer _optimizer = new();

    [Fact]
    public void Optimize_WithFeasibleModel_ShouldReturnNonEmpty()
    {
        var foods = new List<OptimizationFoodInput>
        {
            new(Guid.NewGuid(), "Chicken", 165m, 31m, 0m, 3.6m),
            new(Guid.NewGuid(), "Rice", 130m, 2.7m, 28m, 0.3m)
        };

        var result = _optimizer.Optimize(foods, 1700m, 100m, 600m);

        result.Should().NotBeEmpty();
    }

    [Fact]
    public void Optimize_WithNoFoods_ShouldReturnEmpty()
    {
        var result = _optimizer.Optimize([], 2000m, 100m, 500m);

        result.Should().BeEmpty();
    }
}
