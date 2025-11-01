using DataNexus.Domain.Entities;

namespace DataNexus.Domain.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<UserAccount?> FindByUsernameAsync(string username, CancellationToken ct = default);
        Task<UserAccount?> FindByIdAsync(Guid userId, CancellationToken ct = default);
        Task UpdateAsync(UserAccount user, CancellationToken ct = default);
        Task AddAsync(UserAccount user, CancellationToken ct = default);
    }
}
