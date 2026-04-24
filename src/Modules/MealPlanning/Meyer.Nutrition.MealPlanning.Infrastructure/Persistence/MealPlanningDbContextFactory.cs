using Microsoft.EntityFrameworkCore.Design;

namespace Meyer.Nutrition.MealPlanning.Infrastructure.Persistence;

public sealed class MealPlanningDbContextFactory : IDesignTimeDbContextFactory<MealPlanningDbContext>
{
    public MealPlanningDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("MEYER_NUTRITION_DB")
            ?? "Host=127.0.0.1;Port=5432;Database=meyer_nutrition;Username=postgres;Password=postgres";

        var optionsBuilder = new DbContextOptionsBuilder<MealPlanningDbContext>();
        optionsBuilder.UseNpgsql(connectionString);
        return new MealPlanningDbContext(optionsBuilder.Options);
    }
}
