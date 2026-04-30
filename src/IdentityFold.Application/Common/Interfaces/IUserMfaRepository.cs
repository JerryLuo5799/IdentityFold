using IdentityFold.Domain.Entities;

namespace IdentityFold.Application.Common.Interfaces;

public interface IUserMfaRepository
{
    Task<UserMfa?> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<UserMfa> CreateAsync(UserMfa userMfa, CancellationToken ct = default);
    Task UpdateAsync(UserMfa userMfa, CancellationToken ct = default);
}
