using Microsoft.EntityFrameworkCore;

namespace Meyer.Nutrition.FoodDatabase.Infrastructure.Persistence;

public sealed class FoodDbContext(DbContextOptions<FoodDbContext> options) : DbContext(options)
{
    public DbSet<FoodData> Foods => Set<FoodData>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new FoodDataConfiguration());
    }
}
