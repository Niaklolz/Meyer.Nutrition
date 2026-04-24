using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Meyer.Nutrition.FoodDatabase.Infrastructure.Persistence;

public sealed class FoodDbContextFactory : IDesignTimeDbContextFactory<FoodDbContext>
{
    public FoodDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("MEYER_NUTRITION_DB")
            ?? "Host=127.0.0.1;Port=5432;Database=meyer_nutrition;Username=postgres;Password=postgres";

        var optionsBuilder = new DbContextOptionsBuilder<FoodDbContext>();
        optionsBuilder.UseNpgsql(connectionString);
        return new FoodDbContext(optionsBuilder.Options);
    }
}
