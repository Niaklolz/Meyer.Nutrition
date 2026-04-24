using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meyer.Nutrition.UserManagement.Infrastructure.Persistence;

public sealed class AthleteProfileDataConfiguration : IEntityTypeConfiguration<AthleteProfileData>
{
    public void Configure(EntityTypeBuilder<AthleteProfileData> builder)
    {
        builder.ToTable("athlete_profiles");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.UserId).HasMaxLength(450).IsRequired();
        builder.HasIndex(x => x.UserId).IsUnique();
        builder.Property(x => x.CoachUserId).HasMaxLength(450);
        builder.HasIndex(x => x.CoachUserId);
    }
}
