namespace Meyer.Nutrition.OptimizationEngine.Application.Optimization;

public sealed record RunDailyOptimizationCommand(
    string AthleteUserId,
    decimal TargetCalories,
    decimal MinProteinG,
    decimal MaxGramsPerFood,
    IReadOnlyList<OptimizationFoodInput> Foods) : ICommand<DailyOptimizationResultDto>;

public sealed record DailyOptimizationResultDto(Guid RunId, IReadOnlyDictionary<Guid, decimal> GramsByFoodId);
