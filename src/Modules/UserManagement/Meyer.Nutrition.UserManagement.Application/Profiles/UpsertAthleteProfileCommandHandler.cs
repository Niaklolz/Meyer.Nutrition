namespace Meyer.Nutrition.UserManagement.Application.Profiles;

public sealed class UpsertAthleteProfileCommandHandler(IAthleteProfileRepository profiles)
    : ICommandHandler<UpsertAthleteProfileCommand, Guid>
{
    public async Task<Guid> Handle(UpsertAthleteProfileCommand request, CancellationToken cancellationToken)
    {
        var body = new BodyMetrics(request.WeightKg, request.HeightCm);
        var existing = await profiles.GetByUserIdAsync(request.UserId, cancellationToken);
        if (existing is null)
        {
            var created = AthleteProfile.Create(
                request.UserId,
                request.Sport,
                request.Intensity,
                request.Objective,
                body,
                request.IsMale,
                request.AgeYears);
            await profiles.AddAsync(created, cancellationToken);
            return created.Id;
        }

        existing.Update(
            request.Sport,
            request.Intensity,
            request.Objective,
            body,
            request.IsMale,
            request.AgeYears);
        await profiles.UpdateAsync(existing, cancellationToken);
        return existing.Id;
    }
}
