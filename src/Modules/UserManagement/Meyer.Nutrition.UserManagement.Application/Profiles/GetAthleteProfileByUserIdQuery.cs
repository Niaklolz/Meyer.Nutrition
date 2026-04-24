namespace Meyer.Nutrition.UserManagement.Application.Profiles;

public sealed record GetAthleteProfileByUserIdQuery(string UserId) : IQuery<AthleteProfileDto?>;
