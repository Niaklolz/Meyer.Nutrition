namespace Meyer.Nutrition.UserManagement.Domain.Profiles;

public sealed record EnergyNeeds(decimal KcalPerDay)
{
    public static EnergyNeeds EstimateTdee(
        BodyMetrics body,
        TrainingIntensity intensity,
        bool isMale,
        int ageYears)
    {
        if (ageYears <= 0 || ageYears > 120)
            throw new ArgumentOutOfRangeException(nameof(ageYears), "Age must be between 1 and 120.");

        var w = body.WeightKg;
        var h = body.HeightCm;
        var bmr = isMale
            ? 10m * w + 6.25m * h - 5m * ageYears + 5m
            : 10m * w + 6.25m * h - 5m * ageYears - 161m;

        var factor = intensity switch
        {
            TrainingIntensity.Low => 1.2m,
            TrainingIntensity.Moderate => 1.55m,
            TrainingIntensity.High => 1.725m,
            TrainingIntensity.Elite => 1.9m,
            _ => 1.2m
        };

        return new EnergyNeeds(Math.Round(bmr * factor, 0));
    }
}
