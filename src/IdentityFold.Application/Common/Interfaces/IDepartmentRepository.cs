using IdentityFold.Domain.Entities;

namespace IdentityFold.Application.Common.Interfaces;

public interface IDepartmentRepository
{
    Task<bool> ExistsByCodeAsync(string code, CancellationToken ct = default);
    Task<Guid> InsertAsync(Department department, CancellationToken ct = default);
    Task<Department?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<(List<Department> Departments, int Total)> GetPagedAsync(int page, int pageSize, string? keyword, CancellationToken ct = default);
}
