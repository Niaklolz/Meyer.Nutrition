namespace Meyer.Nutrition.UserManagement.Application.Profiles;

public sealed class AssignAthleteToCoachCommandHandler(IAthleteProfileRepository profiles)
    : ICommandHandler<AssignAthleteToCoachCommand>
{
    public async Task Handle(AssignAthleteToCoachCommand request, CancellationToken cancellationToken)
    {
        var athlete = await profiles.GetByUserIdAsync(request.AthleteUserId, cancellationToken)
            ?? throw new InvalidOperationException("Athlete profile not found.");

        athlete.AssignCoach(request.CoachUserId);
        await profiles.UpdateAsync(athlete, cancellationToken);
    }
}
