using IdentityFold.Core.Entities;

namespace IdentityFold.Core.Interfaces.Repositories;

public interface IApplicationRepository
{
    Task<Application?> FindByIdAsync(long id);
    Task<Application?> FindByOpenIddictApplicationIdAsync(string openIddictApplicationId);
    Task<(List<Application> Items, long Total)> ListAsync(int page, int pageSize, string? keyword = null);
    Task<Application> CreateAsync(Application application);
    Task UpdateAsync(Application application);
    Task DeleteAsync(long id);
    Task<bool> ExistsNameAsync(string name, long? excludeId = null);
}
