using System.Text.Json;

namespace Meyer.Nutrition.OptimizationEngine.Application.Optimization;

public sealed class RunDailyOptimizationCommandHandler(
    IDailyIntakeOptimizer optimizer,
    IOptimizationRunWriter runWriter)
    : ICommandHandler<RunDailyOptimizationCommand, DailyOptimizationResultDto>
{
    public async Task<DailyOptimizationResultDto> Handle(
        RunDailyOptimizationCommand request,
        CancellationToken cancellationToken)
    {
        var grams = optimizer.Optimize(
            request.Foods,
            request.TargetCalories,
            request.MinProteinG,
            request.MaxGramsPerFood);

        var runId = Guid.NewGuid();
        var json = JsonSerializer.Serialize(grams);
        await runWriter.WriteAsync(
            new OptimizationRunDocument(runId, DateTime.UtcNow, request.AthleteUserId, json),
            cancellationToken);

        return new DailyOptimizationResultDto(runId, grams);
    }
}
