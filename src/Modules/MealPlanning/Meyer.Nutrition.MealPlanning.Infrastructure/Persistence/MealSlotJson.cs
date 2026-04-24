namespace Meyer.Nutrition.MealPlanning.Infrastructure.Persistence;

internal sealed class MealSlotJson
{
    public int DayIndex { get; set; }
    public MealType MealType { get; set; }
    public string FoodName { get; set; } = string.Empty;
    public decimal Calories { get; set; }
}
