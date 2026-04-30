using IdentityFold.Domain.Entities;

namespace IdentityFold.Application.Common.Interfaces;

public interface IRoleRepository
{
    Task<bool> ExistsByCodeAsync(string code, CancellationToken ct = default);
    Task<Guid> InsertAsync(Role role, CancellationToken ct = default);
    Task<Role?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<(List<Role> Roles, int Total)> GetPagedAsync(int page, int pageSize, string? keyword, CancellationToken ct = default);
}
