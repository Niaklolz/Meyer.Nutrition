using Microsoft.EntityFrameworkCore.Design;

namespace Meyer.Nutrition.UserManagement.Infrastructure.Persistence;

public sealed class UserManagementDbContextFactory : IDesignTimeDbContextFactory<UserManagementDbContext>
{
    public UserManagementDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("MEYER_NUTRITION_DB")
            ?? "Host=127.0.0.1;Port=5432;Database=meyer_nutrition;Username=postgres;Password=postgres";

        var optionsBuilder = new DbContextOptionsBuilder<UserManagementDbContext>();
        optionsBuilder.UseNpgsql(connectionString);
        return new UserManagementDbContext(optionsBuilder.Options);
    }
}
