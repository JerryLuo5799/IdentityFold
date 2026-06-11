using FreeSql;
using IdentityFold.Core.Entities;
using IdentityFold.Core.Interfaces.Repositories;

namespace IdentityFold.Infrastructure.Persistence.Repositories;

public class GatewayDestinationRepository : BaseRepository<GatewayDestination>, IGatewayDestinationRepository
{
    public GatewayDestinationRepository(IFreeSql db) : base(db) { }

    public Task<GatewayDestination?> FindByIdAsync(long id) =>
        Db.Select<GatewayDestination>().Where(d => d.Id == id).FirstAsync();

    public Task<List<GatewayDestination>> GetEnabledAsync() =>
        Db.Select<GatewayDestination>().Where(d => d.Enabled).ToListAsync();

    public Task<List<GatewayDestination>> GetByRouteIdAsync(long routeId) =>
        Db.Select<GatewayDestination>().Where(d => d.RouteId == routeId).ToListAsync();

    public async Task<GatewayDestination> CreateAsync(GatewayDestination destination)
    {
        PrepareInsert(destination);
        await Db.Insert(destination).ExecuteAffrowsAsync();
        return destination;
    }

    public Task UpdateAsync(GatewayDestination destination) =>
        Db.Update<GatewayDestination>().SetSource(destination).ExecuteAffrowsAsync();

    public Task DeleteAsync(long id) =>
        Db.Delete<GatewayDestination>().Where(d => d.Id == id).ExecuteAffrowsAsync();

    public Task DeleteByRouteIdAsync(long routeId) =>
        Db.Delete<GatewayDestination>().Where(d => d.RouteId == routeId).ExecuteAffrowsAsync();
}
