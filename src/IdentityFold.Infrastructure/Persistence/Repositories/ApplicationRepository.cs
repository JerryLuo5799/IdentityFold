using FreeSql;
using IdentityFold.Core.Entities;
using IdentityFold.Core.Interfaces.Repositories;

namespace IdentityFold.Infrastructure.Persistence.Repositories;

public class ApplicationRepository : BaseRepository<Application>, IApplicationRepository
{
    public ApplicationRepository(IFreeSql db) : base(db) { }

    public Task<Application?> FindByIdAsync(long id) =>
        Db.Select<Application>().Where(a => a.Id == id).FirstAsync();

    public Task<Application?> FindByOpenIddictApplicationIdAsync(string openIddictApplicationId) =>
        Db.Select<Application>().Where(a => a.OpenIddictApplicationId == openIddictApplicationId).FirstAsync();

    public async Task<(List<Application> Items, long Total)> ListAsync(
        int page, int pageSize, string? keyword = null)
    {
        var q = Db.Select<Application>();
        if (!string.IsNullOrWhiteSpace(keyword))
            q = q.Where(a => a.Name.Contains(keyword));

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(a => a.CreatedAt).Page(page, pageSize).ToListAsync();
        return (items, total);
    }

    public async Task<Application> CreateAsync(Application application)
    {
        PrepareInsert(application);
        await Db.Insert(application).ExecuteAffrowsAsync();
        return application;
    }

    public Task UpdateAsync(Application application) =>
        Db.Update<Application>().SetSource(application).ExecuteAffrowsAsync();

    public Task DeleteAsync(long id) =>
        Db.Delete<Application>().Where(a => a.Id == id).ExecuteAffrowsAsync();

    public Task<bool> ExistsNameAsync(string name, long? excludeId = null) =>
        Db.Select<Application>()
          .Where(a => a.Name == name && (excludeId == null || a.Id != excludeId))
          .AnyAsync();
}
