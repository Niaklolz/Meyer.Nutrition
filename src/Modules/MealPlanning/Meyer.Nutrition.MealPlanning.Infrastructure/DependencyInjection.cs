using Meyer.Nutrition.MealPlanning.Infrastructure.Persistence;

namespace Meyer.Nutrition.MealPlanning.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddMealPlanningInfrastructure(this IServiceCollection services)
    {
        services.TryAddScoped<IWeeklyPlanRepository, WeeklyPlanRepository>();
        return services;
    }
}
