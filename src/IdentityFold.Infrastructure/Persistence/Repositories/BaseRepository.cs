using FreeSql;
using IdentityFold.Core.Entities;

namespace IdentityFold.Infrastructure.Persistence.Repositories;

public abstract class BaseRepository<T> where T : BaseEntity
{
    protected readonly IFreeSql Db;

    protected BaseRepository(IFreeSql db) => Db = db;

    protected void PrepareInsert(T entity, long? operatorId = null, string? operatorName = null)
    {
        entity.Id            = SnowflakeIdGenerator.NextId();
        entity.CreatedBy     = operatorId;
        entity.CreatedByName = operatorName;
        entity.CreatedAt     = DateTime.UtcNow;
    }
}
