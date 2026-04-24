namespace Meyer.Nutrition.OptimizationEngine.Application.Optimization;

public interface IDailyIntakeOptimizer
{
    IReadOnlyDictionary<Guid, decimal> Optimize(
        IReadOnlyList<OptimizationFoodInput> foods,
        decimal targetCalories,
        decimal minProteinG,
        decimal maxGramsPerFood);
}
