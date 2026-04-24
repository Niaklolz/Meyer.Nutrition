namespace Meyer.Nutrition.UserManagement.Application.Profiles;

public interface IAthleteProfileRepository
{
    Task<AthleteProfile?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default);
    Task AddAsync(AthleteProfile profile, CancellationToken cancellationToken = default);
    Task UpdateAsync(AthleteProfile profile, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AthleteProfile>> ListByCoachAsync(string coachUserId, CancellationToken cancellationToken = default);
}
