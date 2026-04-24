using Meyer.Nutrition.FoodDatabase.Application.Foods;
using Meyer.Nutrition.FoodDatabase.Domain.Foods;

namespace Meyer.Nutrition.FoodDatabase.Tests.Application;

public sealed class FakeFoodRepository : IFoodRepository
{
    private readonly List<Food> _foods = [];

    public IReadOnlyList<Food> Items => _foods;

    public Task AddAsync(Food food, CancellationToken cancellationToken = default)
    {
        _foods.Add(food);
        return Task.CompletedTask;
    }

    public Task<bool> ExistsWithNameAsync(string name, CancellationToken cancellationToken = default) =>
        Task.FromResult(_foods.Any(f => string.Equals(f.Name, name, StringComparison.OrdinalIgnoreCase)));

    public Task<IReadOnlyList<Food>> ListOrderedByNameAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Food>>(_foods.OrderBy(f => f.Name).ToList());
}
