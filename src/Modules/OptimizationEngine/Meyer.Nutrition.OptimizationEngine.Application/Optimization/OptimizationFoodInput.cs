namespace Meyer.Nutrition.OptimizationEngine.Application.Optimization;

public sealed record OptimizationFoodInput(
    Guid FoodId,
    string Name,
    decimal CaloriesPer100G,
    decimal ProteinPer100G,
    decimal CarbsPer100G,
    decimal FatPer100G);
