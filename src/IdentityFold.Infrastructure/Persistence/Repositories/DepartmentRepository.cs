using FreeSql;
using IdentityFold.Core.Entities;
using IdentityFold.Core.Interfaces.Repositories;

namespace IdentityFold.Infrastructure.Persistence.Repositories;

public class DepartmentRepository : BaseRepository<Department>, IDepartmentRepository
{
    public DepartmentRepository(IFreeSql db) : base(db) { }

    public Task<Department?> FindByIdAsync(long id) =>
        Db.Select<Department>().Where(d => d.Id == id).FirstAsync();

    public Task<List<Department>> ListAllAsync() =>
        Db.Select<Department>().OrderBy(d => d.Level).OrderBy(d => d.OrderIndex).ToListAsync();

    public Task<List<Department>> ListSubtreeAsync(long deptId) =>
        Db.Select<Department>()
          .Where(d => d.Id == deptId || d.Path.Contains($"/{deptId}/"))
          .ToListAsync();

    public async Task<Department> CreateAsync(Department department)
    {
        PrepareInsert(department);
        await Db.Insert(department).ExecuteAffrowsAsync();
        return department;
    }

    public Task UpdateAsync(Department department) =>
        Db.Update<Department>().SetSource(department).ExecuteAffrowsAsync();

    public Task UpdatePathBatchAsync(List<Department> departments) =>
        Db.Update<Department>().SetSource(departments)
          .UpdateColumns(d => new { d.Path, d.Level })
          .ExecuteAffrowsAsync();

    public Task<bool> HasChildrenAsync(long id) =>
        Db.Select<Department>().Where(d => d.ParentId == id).AnyAsync();

    public Task DeleteAsync(long id) =>
        Db.Delete<Department>(id).ExecuteAffrowsAsync();
}
