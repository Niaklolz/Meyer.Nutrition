namespace Meyer.Nutrition.UserManagement.Infrastructure.Persistence;

public sealed class UserManagementDbContext(DbContextOptions<UserManagementDbContext> options) : DbContext(options)
{
    public DbSet<AthleteProfileData> AthleteProfiles => Set<AthleteProfileData>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfiguration(new AthleteProfileDataConfiguration());
}
