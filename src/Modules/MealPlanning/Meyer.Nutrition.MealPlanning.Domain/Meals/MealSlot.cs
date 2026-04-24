namespace Meyer.Nutrition.MealPlanning.Domain.Meals;

public sealed class MealSlot
{
    public int DayIndex { get; }
    public MealType MealType { get; }
    public string FoodName { get; }
    public decimal Calories { get; }

    public MealSlot(int dayIndex, MealType mealType, string foodName, decimal calories)
    {
        if (dayIndex is < 0 or > 6)
            throw new ArgumentOutOfRangeException(nameof(dayIndex), "Day index must be between 0 and 6.");
        if (string.IsNullOrWhiteSpace(foodName))
            throw new ArgumentException("Food name cannot be empty.", nameof(foodName));
        if (calories < 0)
            throw new ArgumentOutOfRangeException(nameof(calories), "Calories cannot be negative.");

        DayIndex = dayIndex;
        MealType = mealType;
        FoodName = foodName.Trim();
        Calories = calories;
    }
}
