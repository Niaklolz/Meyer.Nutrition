namespace Meyer.Nutrition.UserManagement.Application.Profiles;

public sealed record AthleteProfileDto(
    Guid Id,
    string UserId,
    SportType Sport,
    TrainingIntensity Intensity,
    NutritionObjective Objective,
    decimal WeightKg,
    decimal HeightCm,
    decimal Bmi,
    decimal EstimatedTdeeKcal,
    bool IsMale,
    int AgeYears,
    string? CoachUserId);
