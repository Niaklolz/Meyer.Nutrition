namespace Meyer.Nutrition.UserManagement.Application.Profiles;

public sealed record GetAthletesForCoachQuery(string CoachUserId) : IQuery<IReadOnlyList<AthleteSummaryDto>>;
