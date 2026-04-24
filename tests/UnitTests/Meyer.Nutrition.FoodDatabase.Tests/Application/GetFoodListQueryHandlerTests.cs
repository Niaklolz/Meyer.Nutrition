using FluentAssertions;
using Meyer.Nutrition.FoodDatabase.Application.Foods;
using Meyer.Nutrition.FoodDatabase.Domain.Foods;

namespace Meyer.Nutrition.FoodDatabase.Tests.Application;

public sealed class GetFoodListQueryHandlerTests
{
    [Fact]
    public async Task Handle_ShouldReturnOrderedDtos()
    {
        var repo = new FakeFoodRepository();
        await repo.AddAsync(
            Food.CreateCustom(
                "Banana",
                NutritionalValues.Per100Grams(90m, 1m, 23m, 0.2m, 2m),
                Serving.Grams(100m)),
            CancellationToken.None);
        await repo.AddAsync(
            Food.CreateCustom(
                "Apple",
                NutritionalValues.Per100Grams(52m, 0.3m, 14m, 0.2m, 2m),
                Serving.Grams(100m)),
            CancellationToken.None);

        var handler = new GetFoodListQueryHandler(repo);
        var list = await handler.Handle(new GetFoodListQuery(), CancellationToken.None);

        list.Select(x => x.Name).Should().ContainInOrder("Apple", "Banana");
    }
}
