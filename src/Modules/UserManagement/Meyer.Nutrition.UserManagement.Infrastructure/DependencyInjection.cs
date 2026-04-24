using Microsoft.Extensions.DependencyInjection.Extensions;
using Meyer.Nutrition.UserManagement.Infrastructure.Persistence;

namespace Meyer.Nutrition.UserManagement.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddUserManagementInfrastructure(this IServiceCollection services)
    {
        services.TryAddScoped<IAthleteProfileRepository, AthleteProfileRepository>();
        return services;
    }
}
