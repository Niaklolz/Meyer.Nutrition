namespace Meyer.Nutrition.UserManagement.Infrastructure.Persistence;

public sealed class AthleteProfileData
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public SportType Sport { get; set; }
    public TrainingIntensity Intensity { get; set; }
    public NutritionObjective Objective { get; set; }
    public decimal WeightKg { get; set; }
    public decimal HeightCm { get; set; }
    public bool IsMale { get; set; }
    public int AgeYears { get; set; }
    public string? CoachUserId { get; set; }
}
