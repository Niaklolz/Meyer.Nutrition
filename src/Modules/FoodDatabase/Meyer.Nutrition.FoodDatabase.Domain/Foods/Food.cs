namespace Meyer.Nutrition.FoodDatabase.Domain.Foods;

public sealed class Food : AggregateRoot
{
    public FoodId Id { get; }
    public string Name { get; }
    public FoodSource Source { get; }
    public NutritionalValues NutritionPerServing { get; }
    public Serving ReferenceServing { get; }

    public Food(
        FoodId id,
        string name,
        FoodSource source,
        NutritionalValues nutritionPerServing,
        Serving referenceServing)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Food name cannot be empty.", nameof(name));

        Id = id;
        Name = name.Trim();
        Source = source;
        NutritionPerServing = nutritionPerServing;
        ReferenceServing = referenceServing;
    }

    public static Food CreateCustom(
        string name,
        NutritionalValues nutritionPerServing,
        Serving referenceServing) =>
        new(FoodId.New(), name, FoodSource.Custom, nutritionPerServing, referenceServing);

    public static Food FromOpenFoodFacts(
        string name,
        NutritionalValues nutritionPerServing,
        Serving referenceServing) =>
        new(FoodId.New(), name, FoodSource.OpenFoodFacts, nutritionPerServing, referenceServing);
}
