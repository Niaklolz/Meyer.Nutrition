namespace Meyer.Nutrition.UserManagement.Domain.Profiles;

public sealed record BodyMetrics
{
    public decimal WeightKg { get; }
    public decimal HeightCm { get; }

    public BodyMetrics(decimal weightKg, decimal heightCm)
    {
        if (weightKg <= 0)
            throw new ArgumentOutOfRangeException(nameof(weightKg), "Weight must be positive.");
        if (heightCm <= 0)
            throw new ArgumentOutOfRangeException(nameof(heightCm), "Height must be positive.");

        WeightKg = weightKg;
        HeightCm = heightCm;
    }

    public decimal Bmi => WeightKg / (HeightCm / 100m * (HeightCm / 100m));
}
