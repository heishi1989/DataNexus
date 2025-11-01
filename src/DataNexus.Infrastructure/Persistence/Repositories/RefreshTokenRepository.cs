using Microsoft.EntityFrameworkCore;
using DataNexus.Domain.Entities;
using DataNexus.Domain.Interfaces.Repositories;

namespace DataNexus.Infrastructure.Persistence.Repositories
{
    internal class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly DataNexusDbContext _db;

        public RefreshTokenRepository(DataNexusDbContext db) => _db = db;

        public async Task AddAsync(RefreshToken token, CancellationToken ct = default)
        {
            _db.RefreshTokens.Add(token);
            await _db.SaveChangesAsync();
        }
        public async Task<RefreshToken?> FindActiveByHashAsync(string tokenHash, CancellationToken ct = default)
        => await _db.RefreshTokens.FirstOrDefaultAsync(x => x.TokenHash == tokenHash
                && !x.IsRevoked
                && x.ExpiresAt > DateTimeOffset.UtcNow, ct);

        public Task<RefreshToken?> FindAnyByHashAsync(string tokenHash, CancellationToken ct = default)
        => _db.RefreshTokens.FirstOrDefaultAsync(x => x.TokenHash == tokenHash, ct);

        public async  Task<RefreshToken?> FindActiveByUserAndHashAsync(Guid userId, string tokenHash, CancellationToken ct = default)
        => await _db.RefreshTokens.FirstOrDefaultAsync(x =>
                x.UserId == userId
                && x.TokenHash == tokenHash
                && !x.IsRevoked
                && x.ExpiresAt > DateTimeOffset.UtcNow, ct);

        public Task<RefreshToken?> FindAnyByUserAndHashAsync(Guid userId, string tokenHash, CancellationToken ct = default)
        => _db.RefreshTokens.FirstOrDefaultAsync(x =>
               x.UserId == userId
            && x.TokenHash == tokenHash, ct);

        public async  Task<RefreshToken?> GetByIdAsync(Guid id, CancellationToken ct = default)
            => await _db.RefreshTokens.FirstOrDefaultAsync(x => x.Id == id, ct);

        public async Task<IEnumerable<RefreshToken>> GetFamilyAsync(Guid rootOrAnyTokenId, CancellationToken ct = default)
        {
            // Tìm token bất kỳ trong chuỗi, lấy UserId, rồi truy vấn tất cả token của user đó
            var any = await _db.RefreshTokens.FirstOrDefaultAsync(x => x.Id == rootOrAnyTokenId, ct);
            if (any == null)
                return Enumerable.Empty<RefreshToken>();
            return await _db.RefreshTokens.Where(x => x.UserId == any.UserId).ToListAsync(ct);
        }

        public async Task RevokeFamilyAsync(IEnumerable<RefreshToken> family, CancellationToken ct = default)
        {
            foreach (var token in family) token.IsRevoked = true;
            _db.RefreshTokens.UpdateRange(family);
            await _db.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(RefreshToken token, CancellationToken ct = default)
        {
            _db.RefreshTokens.Update(token);
            await _db.SaveChangesAsync(ct);
        }
    }
}
