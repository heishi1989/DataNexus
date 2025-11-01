using Microsoft.EntityFrameworkCore;
using DataNexus.Domain.Entities;
using DataNexus.Domain.Interfaces.Repositories;

namespace DataNexus.Infrastructure.Persistence.Repositories
{
    internal class UserRepository : IUserRepository
    {
        private readonly DataNexusDbContext _db;
        public UserRepository(DataNexusDbContext db) => _db = db;

        public Task<UserAccount?> FindByUsernameAsync(string username, CancellationToken ct = default)
            => _db.Users.FirstOrDefaultAsync(u => u.Username == username, ct);
        public Task<UserAccount?> FindByIdAsync(Guid userId, CancellationToken ct = default)
            => _db.Users.FirstOrDefaultAsync(u => u.Id == userId, ct);

        public async Task UpdateAsync(UserAccount user, CancellationToken ct = default)
        {
            _db.Users.Update(user);
            await _db.SaveChangesAsync(ct);
        }

        public async Task AddAsync(UserAccount user, CancellationToken ct = default)
        {
            _db.Users.Add(user);
            await _db.SaveChangesAsync(ct);
        }
    }
}
