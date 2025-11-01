using DataNexus.Domain.Entities;

namespace DataNexus.Domain.Interfaces.Repositories
{
    public interface IRefreshTokenRepository
    {
        Task AddAsync(RefreshToken token, CancellationToken ct = default);
        Task<RefreshToken?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<RefreshToken?> FindActiveByHashAsync(string tokenHash, CancellationToken ct = default);
        Task<RefreshToken?> FindAnyByHashAsync(string tokenHash, CancellationToken ct = default);
        Task<RefreshToken?> FindActiveByUserAndHashAsync(Guid userId, string tokenHash, CancellationToken ct = default);
        Task<RefreshToken?> FindAnyByUserAndHashAsync(Guid userId, string tokenHash, CancellationToken ct = default);
        Task<IEnumerable<RefreshToken>> GetFamilyAsync(Guid rootOrAnyTokenId, CancellationToken ct = default);
        Task UpdateAsync(RefreshToken token, CancellationToken ct = default);
        Task RevokeFamilyAsync(IEnumerable<RefreshToken> family, CancellationToken ct = default);
    }
}