namespace Meyer.Nutrition.OptimizationEngine.Application.Optimization;

public interface IOptimizationRunWriter
{
    Task WriteAsync(OptimizationRunDocument document, CancellationToken cancellationToken = default);
}

public sealed record OptimizationRunDocument(
    Guid Id,
    DateTime CreatedAtUtc,
    string AthleteUserId,
    string ResultJson);
