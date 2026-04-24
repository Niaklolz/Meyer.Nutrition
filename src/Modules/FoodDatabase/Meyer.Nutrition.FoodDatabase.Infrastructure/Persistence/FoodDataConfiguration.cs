namespace Meyer.Nutrition.FoodDatabase.Infrastructure.Persistence;

public sealed class FoodDataConfiguration : IEntityTypeConfiguration<FoodData>
{
    public void Configure(EntityTypeBuilder<FoodData> builder)
    {
        builder.ToTable("foods");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(512).IsRequired();
        builder.Property(x => x.Source).IsRequired();
        builder.Property(x => x.Calories).HasPrecision(18, 4);
        builder.Property(x => x.ProteinsG).HasPrecision(18, 4);
        builder.Property(x => x.CarbsG).HasPrecision(18, 4);
        builder.Property(x => x.FatsG).HasPrecision(18, 4);
        builder.Property(x => x.FiberG).HasPrecision(18, 4);
        builder.Property(x => x.ServingValue).HasPrecision(18, 4);
        builder.Property(x => x.ServingUnit).HasMaxLength(32).IsRequired();
        builder.HasIndex(x => x.Name);
    }
}
