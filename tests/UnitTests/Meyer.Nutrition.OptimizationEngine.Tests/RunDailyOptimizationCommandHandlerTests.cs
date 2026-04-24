using FluentAssertions;
using Meyer.Nutrition.OptimizationEngine.Application.Optimization;

namespace Meyer.Nutrition.OptimizationEngine.Tests;

public sealed class RunDailyOptimizationCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldPersistAndReturnResult()
    {
        var optimizer = new OrToolsDailyIntakeOptimizer();
        var writer = new FakeOptimizationRunWriter();
        var handler = new RunDailyOptimizationCommandHandler(optimizer, writer);

        var foods = new List<OptimizationFoodInput>
        {
            new(Guid.NewGuid(), "Chicken", 165m, 31m, 0m, 3.6m),
            new(Guid.NewGuid(), "Rice", 130m, 2.7m, 28m, 0.3m)
        };

        var result = await handler.Handle(
            new RunDailyOptimizationCommand("athlete-1", 1700m, 100m, 600m, foods),
            CancellationToken.None);

        result.GramsByFoodId.Should().NotBeEmpty();
        writer.Last.Should().NotBeNull();
    }

    private sealed class FakeOptimizationRunWriter : IOptimizationRunWriter
    {
        public OptimizationRunDocument? Last { get; private set; }

        public Task WriteAsync(OptimizationRunDocument document, CancellationToken cancellationToken = default)
        {
            Last = document;
            return Task.CompletedTask;
        }
    }
}
