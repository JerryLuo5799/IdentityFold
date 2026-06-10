using FreeSql;
using IdentityFold.Core.Entities;
using IdentityFold.Core.Interfaces.Repositories;

namespace IdentityFold.Infrastructure.Persistence.Repositories;

public class GatewayRouteRepository : BaseRepository<GatewayRoute>, IGatewayRouteRepository
{
    public GatewayRouteRepository(IFreeSql db) : base(db) { }

    public Task<GatewayRoute?> FindByIdAsync(long id) =>
        Db.Select<GatewayRoute>().Where(r => r.Id == id).FirstAsync();

    public Task<List<GatewayRoute>> GetEnabledAsync() =>
        Db.Select<GatewayRoute>().Where(r => r.Enabled).OrderBy(r => r.Order).ToListAsync();

    public async Task<(List<GatewayRoute> Items, long Total)> ListAsync(int page, int pageSize, string? keyword = null)
    {
        var q = Db.Select<GatewayRoute>();
        if (!string.IsNullOrWhiteSpace(keyword))
            q = q.Where(r => r.Name.Contains(keyword) || r.RouteId.Contains(keyword));

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(r => r.CreatedAt).Page(page, pageSize).ToListAsync();
        return (items, total);
    }

    public async Task<GatewayRoute> CreateAsync(GatewayRoute route)
    {
        PrepareInsert(route);
        await Db.Insert(route).ExecuteAffrowsAsync();
        return route;
    }

    public Task UpdateAsync(GatewayRoute route) =>
        Db.Update<GatewayRoute>().SetSource(route).ExecuteAffrowsAsync();

    public Task DeleteAsync(long id) =>
        Db.Delete<GatewayRoute>().Where(r => r.Id == id).ExecuteAffrowsAsync();
}
