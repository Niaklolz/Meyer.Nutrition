using FluentAssertions;
using Meyer.Nutrition.FoodDatabase.Application.Foods;

namespace Meyer.Nutrition.FoodDatabase.Tests.Application;

public sealed class ImportFoodsFromOpenFoodFactsCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldImportProducts()
    {
        var repo = new FakeFoodRepository();
        var client = new FakeOpenFoodFactsSearchClient();
        var handler = new ImportFoodsFromOpenFoodFactsCommandHandler(repo, client);

        var result = await handler.Handle(
            new ImportFoodsFromOpenFoodFactsCommand("test", 5),
            CancellationToken.None);

        result.Imported.Should().BeGreaterThan(0);
        repo.Items.Should().NotBeEmpty();
    }

    private sealed class FakeOpenFoodFactsSearchClient : IOpenFoodFactsSearchClient
    {
        public Task<IReadOnlyList<OpenFoodFactsProduct>> SearchAsync(
            string searchTerms,
            int pageSize,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<OpenFoodFactsProduct>>(
            [
                new OpenFoodFactsProduct("Test Food", 200m, 20m, 10m, 5m, 2m)
            ]);
    }
}
