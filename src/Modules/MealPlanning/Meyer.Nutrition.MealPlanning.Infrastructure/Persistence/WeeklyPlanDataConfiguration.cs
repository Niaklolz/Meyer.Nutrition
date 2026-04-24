using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meyer.Nutrition.MealPlanning.Infrastructure.Persistence;

public sealed class WeeklyPlanDataConfiguration : IEntityTypeConfiguration<WeeklyPlanData>
{
    public void Configure(EntityTypeBuilder<WeeklyPlanData> builder)
    {
        builder.ToTable("weekly_plans");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.AthleteUserId).HasMaxLength(450).IsRequired();
        builder.HasIndex(x => new { x.AthleteUserId, x.WeekStart });
    }
}
