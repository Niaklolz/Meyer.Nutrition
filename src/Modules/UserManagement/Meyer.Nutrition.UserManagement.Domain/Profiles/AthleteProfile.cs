namespace Meyer.Nutrition.UserManagement.Domain.Profiles;

public sealed class AthleteProfile : AggregateRoot
{
    public Guid Id { get; }
    public string UserId { get; }
    public SportType Sport { get; private set; }
    public TrainingIntensity Intensity { get; private set; }
    public NutritionObjective Objective { get; private set; }
    public BodyMetrics Body { get; private set; }
    public bool IsMale { get; private set; }
    public int AgeYears { get; private set; }
    public string? CoachUserId { get; private set; }

    public AthleteProfile(
        Guid id,
        string userId,
        SportType sport,
        TrainingIntensity intensity,
        NutritionObjective objective,
        BodyMetrics body,
        bool isMale,
        int ageYears,
        string? coachUserId = null)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("User id cannot be empty.", nameof(userId));

        Id = id;
        UserId = userId.Trim();
        Sport = sport;
        Intensity = intensity;
        Objective = objective;
        Body = body;
        IsMale = isMale;
        AgeYears = ageYears;
        CoachUserId = string.IsNullOrWhiteSpace(coachUserId) ? null : coachUserId.Trim();
    }

    public static AthleteProfile Create(
        string userId,
        SportType sport,
        TrainingIntensity intensity,
        NutritionObjective objective,
        BodyMetrics body,
        bool isMale,
        int ageYears,
        string? coachUserId = null) =>
        new(Guid.NewGuid(), userId, sport, intensity, objective, body, isMale, ageYears, coachUserId);

    public EnergyNeeds ComputeEnergyNeeds() => EnergyNeeds.EstimateTdee(Body, Intensity, IsMale, AgeYears);

    public void Update(
        SportType sport,
        TrainingIntensity intensity,
        NutritionObjective objective,
        BodyMetrics body,
        bool isMale,
        int ageYears)
    {
        Sport = sport;
        Intensity = intensity;
        Objective = objective;
        Body = body;
        IsMale = isMale;
        AgeYears = ageYears;
    }

    public void AssignCoach(string coachUserId)
    {
        if (string.IsNullOrWhiteSpace(coachUserId))
            throw new ArgumentException("Coach user id cannot be empty.", nameof(coachUserId));

        CoachUserId = coachUserId.Trim();
    }

    public void ClearCoach() => CoachUserId = null;
}
