using IdentityFold.Core.Entities;

namespace IdentityFold.Core.Interfaces.Repositories;

public interface IDepartmentRepository
{
    Task<Department?> FindByIdAsync(long id);
    Task<List<Department>> ListAllAsync();
    Task<List<Department>> ListSubtreeAsync(long deptId);
    Task<Department> CreateAsync(Department department);
    Task UpdateAsync(Department department);
    Task UpdatePathBatchAsync(List<Department> departments);
    Task<bool> HasChildrenAsync(long id);
    Task DeleteAsync(long id);
}
