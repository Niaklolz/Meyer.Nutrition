using Microsoft.Extensions.DependencyInjection;

namespace Meyer.Nutrition.FoodDatabase.Application;

/// <summary>
/// Registers FoodDatabase application services. Wolverine handlers are discovered from the composition root
/// together with other modules (see Web Program.cs).
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddFoodDatabaseApplication(this IServiceCollection services) => services;
}
