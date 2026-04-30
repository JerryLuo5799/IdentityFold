using IdentityFold.Domain.Entities;

namespace IdentityFold.Application.Common.Interfaces;

public interface IUserRepository
{
    Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default);
    Task<Guid> InsertAsync(User user, CancellationToken ct = default);
    Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<(List<User> Users, int Total)> GetPagedAsync(int page, int pageSize, string? keyword, CancellationToken ct = default);
    Task UpdateAsync(User user, CancellationToken ct = default);
}
