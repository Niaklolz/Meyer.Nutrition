using FluentAssertions;
using Meyer.Nutrition.FoodDatabase.Application.Foods;
using Meyer.Nutrition.FoodDatabase.Domain.Foods;

namespace Meyer.Nutrition.FoodDatabase.Tests.Application;

public sealed class AddCustomFoodCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldPersistFood()
    {
        var repo = new FakeFoodRepository();
        var handler = new AddCustomFoodCommandHandler(repo);

        var id = await handler.Handle(
            new AddCustomFoodCommand("Oats", 380m, 12m, 60m, 7m, 10m, 100m),
            CancellationToken.None);

        id.Should().NotBeEmpty();
        repo.Items.Should().ContainSingle();
        repo.Items[0].Name.Should().Be("Oats");
        repo.Items[0].Source.Should().Be(Meyer.Nutrition.FoodDatabase.Domain.Foods.FoodSource.Custom);
    }

    [Fact]
    public async Task Handle_WhenDuplicateName_ShouldThrow()
    {
        var repo = new FakeFoodRepository();
        var handler = new AddCustomFoodCommandHandler(repo);
        await handler.Handle(new AddCustomFoodCommand("Rice", 100m, 2m, 22m, 0.5m, 1m, 100m), CancellationToken.None);

        var act = async () => await handler.Handle(
            new AddCustomFoodCommand("Rice", 200m, 5m, 40m, 1m, 2m, 100m),
            CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>();
    }
}
