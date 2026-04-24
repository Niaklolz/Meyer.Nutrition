namespace Meyer.Nutrition.UserManagement.Application.Profiles;

public sealed record UpsertAthleteProfileCommand(
    string UserId,
    SportType Sport,
    TrainingIntensity Intensity,
    NutritionObjective Objective,
    decimal WeightKg,
    decimal HeightCm,
    bool IsMale,
    int AgeYears) : ICommand<Guid>;
