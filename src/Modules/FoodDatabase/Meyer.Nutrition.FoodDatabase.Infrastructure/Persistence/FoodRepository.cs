using Meyer.Nutrition.SharedKernel.ValueObjects;

namespace Meyer.Nutrition.FoodDatabase.Infrastructure.Persistence;

public sealed class FoodRepository(FoodDbContext db) : IFoodRepository
{
    public async Task AddAsync(Food food, CancellationToken cancellationToken = default)
    {
        db.Foods.Add(ToData(food));
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Food>> ListOrderedByNameAsync(CancellationToken cancellationToken = default)
    {
        var rows = await db.Foods.AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);
        return rows.Select(ToDomain).ToList();
    }

    public Task<bool> ExistsWithNameAsync(string name, CancellationToken cancellationToken = default) =>
        db.Foods.AsNoTracking().AnyAsync(x => x.Name == name, cancellationToken);

    private static FoodData ToData(Food food) =>
        new()
        {
            Id = food.Id.Value,
            Name = food.Name,
            Source = food.Source,
            Calories = food.NutritionPerServing.Calories,
            ProteinsG = food.NutritionPerServing.ProteinsG,
            CarbsG = food.NutritionPerServing.CarbsG,
            FatsG = food.NutritionPerServing.FatsG,
            FiberG = food.NutritionPerServing.FiberG,
            ServingValue = food.ReferenceServing.Portion.Value,
            ServingUnit = food.ReferenceServing.Portion.Unit
        };

    private static Food ToDomain(FoodData row)
    {
        var id = FoodId.From(row.Id);
        var nutrition = new NutritionalValues(
            row.Calories,
            row.ProteinsG,
            row.CarbsG,
            row.FatsG,
            row.FiberG);
        var serving = new Serving(Quantity.Of(row.ServingValue, row.ServingUnit));
        return new Food(id, row.Name, row.Source, nutrition, serving);
    }
}
