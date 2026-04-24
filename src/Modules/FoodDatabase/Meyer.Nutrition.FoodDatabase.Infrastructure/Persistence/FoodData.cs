namespace Meyer.Nutrition.FoodDatabase.Infrastructure.Persistence;

public sealed class FoodData
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public FoodSource Source { get; set; }
    public decimal Calories { get; set; }
    public decimal ProteinsG { get; set; }
    public decimal CarbsG { get; set; }
    public decimal FatsG { get; set; }
    public decimal FiberG { get; set; }
    public decimal ServingValue { get; set; }
    public string ServingUnit { get; set; } = "g";
}
