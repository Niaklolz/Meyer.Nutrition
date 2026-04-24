namespace Meyer.Nutrition.UserManagement.Application.Profiles;

public sealed class GetAthletesForCoachQueryHandler(IAthleteProfileRepository profiles)
    : IQueryHandler<GetAthletesForCoachQuery, IReadOnlyList<AthleteSummaryDto>>
{
    public async Task<IReadOnlyList<AthleteSummaryDto>> Handle(
        GetAthletesForCoachQuery request,
        CancellationToken cancellationToken)
    {
        var list = await profiles.ListByCoachAsync(request.CoachUserId, cancellationToken);
        return list.Select(p => new AthleteSummaryDto(p.UserId, p.Sport, p.ComputeEnergyNeeds().KcalPerDay)).ToList();
    }
}
