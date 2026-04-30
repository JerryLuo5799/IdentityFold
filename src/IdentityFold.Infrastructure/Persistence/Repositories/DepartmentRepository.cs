using FreeSql;
using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Domain.Entities;

namespace IdentityFold.Infrastructure.Persistence.Repositories;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly IFreeSql _freeSql;

    public DepartmentRepository(IFreeSql freeSql)
    {
        _freeSql = freeSql;
    }

    public async Task<bool> ExistsByCodeAsync(string code, CancellationToken ct = default)
    {
        return await _freeSql.Select<Department>()
            .AnyAsync(d => d.Code == code, ct);
    }

    public async Task<Guid> InsertAsync(Department department, CancellationToken ct = default)
    {
        await _freeSql.Insert(department).ExecuteAffrowsAsync(ct);
        return department.Id;
    }

    public async Task<Department?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _freeSql.Select<Department>()
            .Where(d => d.Id == id)
            .FirstAsync(ct);
    }

    public async Task<(List<Department> Departments, int Total)> GetPagedAsync(int page, int pageSize, string? keyword, CancellationToken ct = default)
    {
        var query = _freeSql.Select<Department>();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(d =>
                d.Name.Contains(keyword) ||
                d.Code.Contains(keyword));
        }

        var total = (int)await query.CountAsync(ct);

        var departments = await query
            .OrderByDescending(d => d.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (departments, total);
    }
}
