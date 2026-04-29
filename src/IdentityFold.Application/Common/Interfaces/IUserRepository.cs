using IdentityFold.Domain.Entities;

namespace IdentityFold.Application.Common.Interfaces;

public interface IUserRepository
{
    Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default);
    Task<Guid> InsertAsync(User user, CancellationToken ct = default);
}
