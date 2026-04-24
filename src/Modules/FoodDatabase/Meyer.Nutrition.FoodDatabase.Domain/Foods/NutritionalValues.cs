namespace Meyer.Nutrition.FoodDatabase.Domain.Foods;

public sealed record NutritionalValues
{
    public decimal Calories { get; }
    public decimal ProteinsG { get; }
    public decimal CarbsG { get; }
    public decimal FatsG { get; }
    public decimal FiberG { get; }

    public NutritionalValues(decimal calories, decimal proteinsG, decimal carbsG, decimal fatsG, decimal fiberG)
    {
        if (calories < 0)
            throw new ArgumentOutOfRangeException(nameof(calories), "Calories cannot be negative.");
        if (proteinsG < 0)
            throw new ArgumentOutOfRangeException(nameof(proteinsG), "Proteins cannot be negative.");
        if (carbsG < 0)
            throw new ArgumentOutOfRangeException(nameof(carbsG), "Carbohydrates cannot be negative.");
        if (fatsG < 0)
            throw new ArgumentOutOfRangeException(nameof(fatsG), "Fats cannot be negative.");
        if (fiberG < 0)
            throw new ArgumentOutOfRangeException(nameof(fiberG), "Fiber cannot be negative.");

        Calories = calories;
        ProteinsG = proteinsG;
        CarbsG = carbsG;
        FatsG = fatsG;
        FiberG = fiberG;
    }

    public static NutritionalValues Per100Grams(
        decimal calories,
        decimal proteinsG,
        decimal carbsG,
        decimal fatsG,
        decimal fiberG) =>
        new(calories, proteinsG, carbsG, fatsG, fiberG);
}
