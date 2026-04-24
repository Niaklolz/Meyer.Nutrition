namespace Meyer.Nutrition.FoodDatabase.Application.Foods;

public interface IFoodRepository
{
    Task AddAsync(Food food, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Food>> ListOrderedByNameAsync(CancellationToken cancellationToken = default);
    Task<bool> ExistsWithNameAsync(string name, CancellationToken cancellationToken = default);
}
