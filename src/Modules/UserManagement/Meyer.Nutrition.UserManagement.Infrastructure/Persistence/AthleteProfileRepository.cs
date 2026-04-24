namespace Meyer.Nutrition.UserManagement.Infrastructure.Persistence;

public sealed class AthleteProfileRepository(UserManagementDbContext db) : IAthleteProfileRepository
{
    public async Task AddAsync(AthleteProfile profile, CancellationToken cancellationToken = default)
    {
        db.AthleteProfiles.Add(ToData(profile));
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<AthleteProfile?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default)
    {
        var row = await db.AthleteProfiles.AsNoTracking()
            .SingleOrDefaultAsync(x => x.UserId == userId, cancellationToken);
        return row is null ? null : ToDomain(row);
    }

    public async Task<IReadOnlyList<AthleteProfile>> ListByCoachAsync(
        string coachUserId,
        CancellationToken cancellationToken = default)
    {
        var rows = await db.AthleteProfiles.AsNoTracking()
            .Where(x => x.CoachUserId == coachUserId)
            .OrderBy(x => x.UserId)
            .ToListAsync(cancellationToken);
        return rows.Select(ToDomain).ToList();
    }

    public async Task UpdateAsync(AthleteProfile profile, CancellationToken cancellationToken = default)
    {
        var row = await db.AthleteProfiles.SingleAsync(x => x.Id == profile.Id, cancellationToken);
        Apply(row, profile);
        await db.SaveChangesAsync(cancellationToken);
    }

    private static AthleteProfileData ToData(AthleteProfile p) =>
        new()
        {
            Id = p.Id,
            UserId = p.UserId,
            Sport = p.Sport,
            Intensity = p.Intensity,
            Objective = p.Objective,
            WeightKg = p.Body.WeightKg,
            HeightCm = p.Body.HeightCm,
            IsMale = p.IsMale,
            AgeYears = p.AgeYears,
            CoachUserId = p.CoachUserId
        };

    private static AthleteProfile ToDomain(AthleteProfileData row) =>
        new(
            row.Id,
            row.UserId,
            row.Sport,
            row.Intensity,
            row.Objective,
            new BodyMetrics(row.WeightKg, row.HeightCm),
            row.IsMale,
            row.AgeYears,
            row.CoachUserId);

    private static void Apply(AthleteProfileData row, AthleteProfile p)
    {
        row.Sport = p.Sport;
        row.Intensity = p.Intensity;
        row.Objective = p.Objective;
        row.WeightKg = p.Body.WeightKg;
        row.HeightCm = p.Body.HeightCm;
        row.IsMale = p.IsMale;
        row.AgeYears = p.AgeYears;
        row.CoachUserId = p.CoachUserId;
    }
}
