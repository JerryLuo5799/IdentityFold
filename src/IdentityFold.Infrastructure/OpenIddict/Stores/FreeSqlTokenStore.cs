using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using System.Text.Json;
using FreeSql;
using IdentityFold.Infrastructure.OpenIddict.Entities;
using IdentityFold.Infrastructure.Persistence;
using OpenIddict.Abstractions;

namespace IdentityFold.Infrastructure.OpenIddict.Stores;

public class FreeSqlTokenStore : IOpenIddictTokenStore<OidcToken>
{
    private readonly IFreeSql _db;
    public FreeSqlTokenStore(IFreeSql db) => _db = db;

    public ValueTask<long> CountAsync(CancellationToken ct) => new(_db.Select<OidcToken>().CountAsync(ct));
    public ValueTask<long> CountAsync<TResult>(Func<IQueryable<OidcToken>, IQueryable<TResult>> q, CancellationToken ct) => throw new NotSupportedException();

    public async ValueTask CreateAsync(OidcToken t, CancellationToken ct)
    { t.Id = SnowflakeIdGenerator.NextId(); await _db.Insert(t).ExecuteAffrowsAsync(ct); }

    public async ValueTask DeleteAsync(OidcToken t, CancellationToken ct) =>
        await _db.Delete<OidcToken>(t.Id).ExecuteAffrowsAsync(ct);

    public async IAsyncEnumerable<OidcToken> FindAsync(string? subject, string? client, [EnumeratorCancellation] CancellationToken ct)
    { if (!long.TryParse(client, out var cid)) yield break; foreach (var t in await _db.Select<OidcToken>().Where(t => t.Subject == subject && t.ApplicationId == cid).ToListAsync(ct)) yield return t; }

    public async IAsyncEnumerable<OidcToken> FindAsync(string? subject, string? client, string? status, [EnumeratorCancellation] CancellationToken ct)
    { if (!long.TryParse(client, out var cid)) yield break; foreach (var t in await _db.Select<OidcToken>().Where(t => t.Subject == subject && t.ApplicationId == cid && t.Status == status).ToListAsync(ct)) yield return t; }

    public async IAsyncEnumerable<OidcToken> FindAsync(string? subject, string? client, string? status, string? type, [EnumeratorCancellation] CancellationToken ct)
    { if (!long.TryParse(client, out var cid)) yield break; foreach (var t in await _db.Select<OidcToken>().Where(t => t.Subject == subject && t.ApplicationId == cid && t.Status == status && t.Type == type).ToListAsync(ct)) yield return t; }

    public async IAsyncEnumerable<OidcToken> FindByApplicationIdAsync(string id, [EnumeratorCancellation] CancellationToken ct)
    { if (!long.TryParse(id, out var aid)) yield break; foreach (var t in await _db.Select<OidcToken>().Where(t => t.ApplicationId == aid).ToListAsync(ct)) yield return t; }

    public async IAsyncEnumerable<OidcToken> FindByAuthorizationIdAsync(string id, [EnumeratorCancellation] CancellationToken ct)
    { if (!long.TryParse(id, out var aid)) yield break; foreach (var t in await _db.Select<OidcToken>().Where(t => t.AuthorizationId == aid).ToListAsync(ct)) yield return t; }

    public ValueTask<OidcToken?> FindByIdAsync(string id, CancellationToken ct) =>
        long.TryParse(id, out var lid) ? new(_db.Select<OidcToken>().Where(t => t.Id == lid).FirstAsync(ct)) : new((OidcToken?)null);

    public ValueTask<OidcToken?> FindByReferenceIdAsync(string id, CancellationToken ct) =>
        new(_db.Select<OidcToken>().Where(t => t.ReferenceId == id).FirstAsync(ct));

    public async IAsyncEnumerable<OidcToken> FindBySubjectAsync(string subject, [EnumeratorCancellation] CancellationToken ct)
    { foreach (var t in await _db.Select<OidcToken>().Where(t => t.Subject == subject).ToListAsync(ct)) yield return t; }

    public ValueTask<string?> GetApplicationIdAsync(OidcToken t, CancellationToken ct) => new(t.ApplicationId?.ToString());
    public ValueTask<string?> GetAuthorizationIdAsync(OidcToken t, CancellationToken ct) => new(t.AuthorizationId?.ToString());
    public ValueTask<DateTimeOffset?> GetCreationDateAsync(OidcToken t, CancellationToken ct) => new(t.CreationDate.HasValue ? new DateTimeOffset(t.CreationDate.Value) : null);
    public ValueTask<DateTimeOffset?> GetExpirationDateAsync(OidcToken t, CancellationToken ct) => new(t.ExpirationDate.HasValue ? new DateTimeOffset(t.ExpirationDate.Value) : null);
    public ValueTask<string?> GetIdAsync(OidcToken t, CancellationToken ct) => new(t.Id.ToString());
    public ValueTask<string?> GetPayloadAsync(OidcToken t, CancellationToken ct) => new(t.Payload);
    public ValueTask<DateTimeOffset?> GetRedemptionDateAsync(OidcToken t, CancellationToken ct) => new(t.RedemptionDate.HasValue ? new DateTimeOffset(t.RedemptionDate.Value) : null);
    public ValueTask<string?> GetReferenceIdAsync(OidcToken t, CancellationToken ct) => new(t.ReferenceId);
    public ValueTask<string?> GetStatusAsync(OidcToken t, CancellationToken ct) => new(t.Status);
    public ValueTask<string?> GetSubjectAsync(OidcToken t, CancellationToken ct) => new(t.Subject);
    public ValueTask<string?> GetTypeAsync(OidcToken t, CancellationToken ct) => new(t.Type);

    public ValueTask<ImmutableDictionary<string, JsonElement>> GetPropertiesAsync(OidcToken t, CancellationToken ct)
    { if (string.IsNullOrEmpty(t.Properties)) return new(ImmutableDictionary<string, JsonElement>.Empty); return new(JsonSerializer.Deserialize<ImmutableDictionary<string, JsonElement>>(t.Properties) ?? ImmutableDictionary<string, JsonElement>.Empty); }

    public ValueTask<OidcToken> InstantiateAsync(CancellationToken ct) => new(new OidcToken());

    public async IAsyncEnumerable<OidcToken> ListAsync(int? count, int? offset, [EnumeratorCancellation] CancellationToken ct)
    { var q = _db.Select<OidcToken>().OrderBy(t => t.Id); if (offset.HasValue) q = q.Skip(offset.Value); if (count.HasValue) q = q.Take(count.Value); foreach (var t in await q.ToListAsync(ct)) yield return t; }

    public async IAsyncEnumerable<TResult> ListAsync<TState, TResult>(Func<IQueryable<OidcToken>, TState, IQueryable<TResult>> q, TState state, [EnumeratorCancellation] CancellationToken ct) { yield break; }

    public async ValueTask<TResult> GetAsync<TState, TResult>(
        Func<IQueryable<OidcToken>, TState, IQueryable<TResult>> query, TState state, CancellationToken ct)
    {
        var result = await query(_db.Select<OidcToken>().AsQueryable(), state).FirstOrDefaultAsync(ct);
        return result!;
    }

    public async ValueTask<long> PruneAsync(DateTimeOffset threshold, CancellationToken ct) =>
        await _db.Delete<OidcToken>().Where(t => t.ExpirationDate < threshold.UtcDateTime).ExecuteAffrowsAsync(ct);

    public async ValueTask<long> RevokeAsync(string? subject, string? client, string? status, string? type, CancellationToken ct)
    {
        var q = _db.Update<OidcToken>().Set(t => t.Status, OpenIddictConstants.Statuses.Revoked);
        if (!string.IsNullOrEmpty(subject)) q = q.Where(t => t.Subject == subject);
        if (!string.IsNullOrEmpty(client) && long.TryParse(client, out var cid)) q = q.Where(t => t.ApplicationId == cid);
        if (!string.IsNullOrEmpty(status)) q = q.Where(t => t.Status == status);
        if (!string.IsNullOrEmpty(type)) q = q.Where(t => t.Type == type);
        return await q.ExecuteAffrowsAsync(ct);
    }

    public async ValueTask<long> RevokeByApplicationIdAsync(string id, CancellationToken ct)
    {
        if (!long.TryParse(id, out var aid)) return 0;
        return await _db.Update<OidcToken>()
            .Set(t => t.Status, OpenIddictConstants.Statuses.Revoked)
            .Where(t => t.ApplicationId == aid)
            .ExecuteAffrowsAsync(ct);
    }

    public async ValueTask<long> RevokeByAuthorizationIdAsync(string id, CancellationToken ct)
    {
        if (!long.TryParse(id, out var aid)) return 0;
        return await _db.Update<OidcToken>()
            .Set(t => t.Status, OpenIddictConstants.Statuses.Revoked)
            .Where(t => t.AuthorizationId == aid)
            .ExecuteAffrowsAsync(ct);
    }

    public async ValueTask<long> RevokeBySubjectAsync(string subject, CancellationToken ct) =>
        await _db.Update<OidcToken>()
            .Set(t => t.Status, OpenIddictConstants.Statuses.Revoked)
            .Where(t => t.Subject == subject)
            .ExecuteAffrowsAsync(ct);

    public ValueTask SetApplicationIdAsync(OidcToken t, string? id, CancellationToken ct) { t.ApplicationId = long.TryParse(id, out var lid) ? lid : null; return default; }
    public ValueTask SetAuthorizationIdAsync(OidcToken t, string? id, CancellationToken ct) { t.AuthorizationId = long.TryParse(id, out var lid) ? lid : null; return default; }
    public ValueTask SetCreationDateAsync(OidcToken t, DateTimeOffset? d, CancellationToken ct) { t.CreationDate = d?.UtcDateTime; return default; }
    public ValueTask SetExpirationDateAsync(OidcToken t, DateTimeOffset? d, CancellationToken ct) { t.ExpirationDate = d?.UtcDateTime; return default; }
    public ValueTask SetPayloadAsync(OidcToken t, string? v, CancellationToken ct) { t.Payload = v; return default; }
    public ValueTask SetRedemptionDateAsync(OidcToken t, DateTimeOffset? d, CancellationToken ct) { t.RedemptionDate = d?.UtcDateTime; return default; }
    public ValueTask SetReferenceIdAsync(OidcToken t, string? v, CancellationToken ct) { t.ReferenceId = v; return default; }
    public ValueTask SetStatusAsync(OidcToken t, string? v, CancellationToken ct) { t.Status = v; return default; }
    public ValueTask SetSubjectAsync(OidcToken t, string? v, CancellationToken ct) { t.Subject = v; return default; }
    public ValueTask SetTypeAsync(OidcToken t, string? v, CancellationToken ct) { t.Type = v; return default; }
    public ValueTask SetPropertiesAsync(OidcToken t, ImmutableDictionary<string, JsonElement> v, CancellationToken ct) { t.Properties = v.Count > 0 ? JsonSerializer.Serialize(v) : null; return default; }

    public async ValueTask UpdateAsync(OidcToken t, CancellationToken ct) =>
        await _db.Update<OidcToken>().SetSource(t).ExecuteAffrowsAsync(ct);

    public ValueTask PopulateAsync(OidcToken t, OpenIddictTokenDescriptor d, CancellationToken ct)
    { t.Subject = d.Subject; t.Type = d.Type; t.Status = d.Status; t.Payload = d.Payload; return default; }

    public ValueTask PopulateAsync(OpenIddictTokenDescriptor d, OidcToken t, CancellationToken ct)
    { d.Subject = t.Subject; d.Type = t.Type; d.Status = t.Status; d.Payload = t.Payload; return default; }
}
