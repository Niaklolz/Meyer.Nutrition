using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Meyer.Nutrition.OptimizationEngine.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddOptimizationEngineInfrastructure(this IServiceCollection services)
    {
        services.TryAddSingleton<IOptimizationRunWriter>(sp =>
        {
            var client = sp.GetRequiredService<IMongoClient>();
            var configuration = sp.GetRequiredService<IConfiguration>();
            var databaseName = configuration["OptimizationMongo:DatabaseName"] ?? "meyer-nutrition-logs";
            var database = client.GetDatabase(databaseName);
            return new MongoOptimizationRunWriter(database);
        });

        return services;
    }
}
