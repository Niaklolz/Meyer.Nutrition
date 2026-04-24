namespace Meyer.Nutrition.MealPlanning.Infrastructure.Persistence;

public sealed class MealPlanningDbContext(DbContextOptions<MealPlanningDbContext> options) : DbContext(options)
{
    public DbSet<WeeklyPlanData> WeeklyPlans => Set<WeeklyPlanData>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfiguration(new WeeklyPlanDataConfiguration());
}
