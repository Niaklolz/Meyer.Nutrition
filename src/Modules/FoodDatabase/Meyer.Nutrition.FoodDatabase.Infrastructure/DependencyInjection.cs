using Meyer.Nutrition.FoodDatabase.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Meyer.Nutrition.FoodDatabase.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddFoodDatabaseInfrastructure(this IServiceCollection services)
    {
        services.TryAddScoped<IFoodRepository, FoodRepository>();
        services.AddHttpClient<IOpenFoodFactsSearchClient, OpenFoodFactsSearchClient>(client =>
        {
            client.BaseAddress = new Uri("https://world.openfoodfacts.org/");
            client.DefaultRequestHeaders.UserAgent.ParseAdd(
                "Meyer.Nutrition/1.0 (https://github.com/meyer-nutrition; contact@example.com)");
        });
        return services;
    }
}
