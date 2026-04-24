using Microsoft.Extensions.DependencyInjection;
using Meyer.Nutrition.OptimizationEngine.Application.Optimization;

namespace Meyer.Nutrition.OptimizationEngine.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddOptimizationEngineApplication(this IServiceCollection services)
    {
        services.AddSingleton<IDailyIntakeOptimizer, OrToolsDailyIntakeOptimizer>();
        return services;
    }
}
