namespace Meyer.Nutrition.UserManagement.Application.Profiles;

public sealed class GetAthleteProfileByUserIdQueryHandler(IAthleteProfileRepository profiles)
    : IQueryHandler<GetAthleteProfileByUserIdQuery, AthleteProfileDto?>
{
    public async Task<AthleteProfileDto?> Handle(
        GetAthleteProfileByUserIdQuery request,
        CancellationToken cancellationToken)
    {
        var p = await profiles.GetByUserIdAsync(request.UserId, cancellationToken);
        if (p is null)
            return null;

        var tdee = p.ComputeEnergyNeeds();
        return new AthleteProfileDto(
            p.Id,
            p.UserId,
            p.Sport,
            p.Intensity,
            p.Objective,
            p.Body.WeightKg,
            p.Body.HeightCm,
            Math.Round(p.Body.Bmi, 2),
            tdee.KcalPerDay,
            p.IsMale,
            p.AgeYears,
            p.CoachUserId);
    }
}
