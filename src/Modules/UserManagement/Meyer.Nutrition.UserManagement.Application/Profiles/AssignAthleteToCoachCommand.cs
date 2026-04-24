namespace Meyer.Nutrition.UserManagement.Application.Profiles;

public sealed record AssignAthleteToCoachCommand(string CoachUserId, string AthleteUserId) : ICommand;
