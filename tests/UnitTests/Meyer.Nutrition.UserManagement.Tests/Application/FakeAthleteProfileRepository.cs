using Meyer.Nutrition.UserManagement.Application.Profiles;
using Meyer.Nutrition.UserManagement.Domain.Profiles;

namespace Meyer.Nutrition.UserManagement.Tests.Application;

public sealed class FakeAthleteProfileRepository : IAthleteProfileRepository
{
    private readonly List<AthleteProfile> _profiles = [];

    public Task AddAsync(AthleteProfile profile, CancellationToken cancellationToken = default)
    {
        _profiles.Add(profile);
        return Task.CompletedTask;
    }

    public Task<AthleteProfile?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default) =>
        Task.FromResult(_profiles.SingleOrDefault(p => p.UserId == userId));

    public Task<IReadOnlyList<AthleteProfile>> ListByCoachAsync(
        string coachUserId,
        CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<AthleteProfile>>(_profiles.Where(p => p.CoachUserId == coachUserId).ToList());

    public Task UpdateAsync(AthleteProfile profile, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;
}
