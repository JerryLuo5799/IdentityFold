using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using System.Text.Json;
using FreeSql;
using IdentityFold.Infrastructure.OpenIddict.Entities;
using IdentityFold.Infrastructure.Persistence;
using OpenIddict.Abstractions;

namespace IdentityFold.Infrastructure.OpenIddict.Stores;

public class FreeSqlAuthorizationStore : IOpenIddictAuthorizationStore<OidcAuthorization>
{
    private readonly IFreeSql _db;
    public FreeSqlAuthorizationStore(IFreeSql db) => _db = db;

    public ValueTask<long> CountAsync(CancellationToken ct) => new(_db.Select<OidcAuthorization>().CountAsync(ct));
    public ValueTask<long> CountAsync<TResult>(Func<IQueryable<OidcAuthorization>, IQueryable<TResult>> q, CancellationToken ct) => throw new NotSupportedException();

    public async ValueTask CreateAsync(OidcAuthorization a, CancellationToken ct)
    { a.Id = SnowflakeIdGenerator.NextId(); await _db.Insert(a).ExecuteAffrowsAsync(ct); }

    public async ValueTask DeleteAsync(OidcAuthorization a, CancellationToken ct) =>
        await _db.Delete<OidcAuthorization>(a.Id).ExecuteAffrowsAsync(ct);

    public async IAsyncEnumerable<OidcAuthorization> FindAsync(string? subject, string? client, [EnumeratorCancellation] CancellationToken ct)
    { if (!long.TryParse(client, out var cid)) yield break; foreach (var a in await _db.Select<OidcAuthorization>().Where(a => a.Subject == subject && a.ApplicationId == cid).ToListAsync(ct)) yield return a; }

    public async IAsyncEnumerable<OidcAuthorization> FindAsync(string? subject, string? client, string? status, [EnumeratorCancellation] CancellationToken ct)
    { if (!long.TryParse(client, out var cid)) yield break; foreach (var a in await _db.Select<OidcAuthorization>().Where(a => a.Subject == subject && a.ApplicationId == cid && a.Status == status).ToListAsync(ct)) yield return a; }

    public async IAsyncEnumerable<OidcAuthorization> FindAsync(string? subject, string? client, string? status, string? type, [EnumeratorCancellation] CancellationToken ct)
    { if (!long.TryParse(client, out var cid)) yield break; foreach (var a in await _db.Select<OidcAuthorization>().Where(a => a.Subject == subject && a.ApplicationId == cid && a.Status == status && a.Type == type).ToListAsync(ct)) yield return a; }

    public async IAsyncEnumerable<OidcAuthorization> FindAsync(string? subject, string? client, string? status, string? type, ImmutableArray<string>? scopes, [EnumeratorCancellation] CancellationToken ct)
    { await foreach (var a in FindAsync(subject, client, status, type, ct)) yield return a; }

    public async IAsyncEnumerable<OidcAuthorization> FindByApplicationIdAsync(string id, [EnumeratorCancellation] CancellationToken ct)
    { if (!long.TryParse(id, out var aid)) yield break; foreach (var a in await _db.Select<OidcAuthorization>().Where(a => a.ApplicationId == aid).ToListAsync(ct)) yield return a; }

    public ValueTask<OidcAuthorization?> FindByIdAsync(string id, CancellationToken ct) =>
        long.TryParse(id, out var lid) ? new(_db.Select<OidcAuthorization>().Where(a => a.Id == lid).FirstAsync(ct)) : new((OidcAuthorization?)null);

    public async IAsyncEnumerable<OidcAuthorization> FindBySubjectAsync(string subject, [EnumeratorCancellation] CancellationToken ct)
    { foreach (var a in await _db.Select<OidcAuthorization>().Where(a => a.Subject == subject).ToListAsync(ct)) yield return a; }

    public ValueTask<string?> GetApplicationIdAsync(OidcAuthorization a, CancellationToken ct) => new(a.ApplicationId?.ToString());
    public ValueTask<DateTimeOffset?> GetCreationDateAsync(OidcAuthorization a, CancellationToken ct) => new(a.CreationDate.HasValue ? new DateTimeOffset(a.CreationDate.Value) : null);
    public ValueTask<DateTimeOffset?> GetExpirationDateAsync(OidcAuthorization a, CancellationToken ct) => new(a.ExpirationDate.HasValue ? new DateTimeOffset(a.ExpirationDate.Value) : null);
    public ValueTask<string?> GetIdAsync(OidcAuthorization a, CancellationToken ct) => new(a.Id.ToString());
    public ValueTask<string?> GetStatusAsync(OidcAuthorization a, CancellationToken ct) => new(a.Status);
    public ValueTask<string?> GetSubjectAsync(OidcAuthorization a, CancellationToken ct) => new(a.Subject);
    public ValueTask<string?> GetTypeAsync(OidcAuthorization a, CancellationToken ct) => new(a.Type);

    public ValueTask<ImmutableArray<string>> GetScopesAsync(OidcAuthorization a, CancellationToken ct) =>
        new(string.IsNullOrEmpty(a.Scopes) ? ImmutableArray<string>.Empty : JsonSerializer.Deserialize<ImmutableArray<string>>(a.Scopes));

    public ValueTask<ImmutableDictionary<string, JsonElement>> GetPropertiesAsync(OidcAuthorization a, CancellationToken ct)
    { if (string.IsNullOrEmpty(a.Properties)) return new(ImmutableDictionary<string, JsonElement>.Empty); return new(JsonSerializer.Deserialize<ImmutableDictionary<string, JsonElement>>(a.Properties) ?? ImmutableDictionary<string, JsonElement>.Empty); }

    public ValueTask<OidcAuthorization> InstantiateAsync(CancellationToken ct) => new(new OidcAuthorization());

    public async IAsyncEnumerable<OidcAuthorization> ListAsync(int? count, int? offset, [EnumeratorCancellation] CancellationToken ct)
    { var q = _db.Select<OidcAuthorization>().OrderBy(a => a.Id); if (offset.HasValue) q = q.Skip(offset.Value); if (count.HasValue) q = q.Take(count.Value); foreach (var a in await q.ToListAsync(ct)) yield return a; }

    public async IAsyncEnumerable<TResult> ListAsync<TState, TResult>(Func<IQueryable<OidcAuthorization>, TState, IQueryable<TResult>> q, TState state, [EnumeratorCancellation] CancellationToken ct) { yield break; }

    public async ValueTask<TResult> GetAsync<TState, TResult>(
        Func<IQueryable<OidcAuthorization>, TState, IQueryable<TResult>> query, TState state, CancellationToken ct)
    {
        var result = await query(_db.Select<OidcAuthorization>().AsQueryable(), state).FirstOrDefaultAsync(ct);
        return result!;
    }

    public async ValueTask<long> PruneAsync(DateTimeOffset threshold, CancellationToken ct) =>
        await _db.Delete<OidcAuthorization>().Where(a => a.ExpirationDate < threshold.UtcDateTime).ExecuteAffrowsAsync(ct);

    public async ValueTask<long> RevokeAsync(string? subject, string? client, string? status, string? type, CancellationToken ct)
    {
        var q = _db.Update<OidcAuthorization>().Set(a => a.Status, OpenIddictConstants.Statuses.Revoked);
        if (!string.IsNullOrEmpty(subject)) q = q.Where(a => a.Subject == subject);
        if (!string.IsNullOrEmpty(client) && long.TryParse(client, out var cid)) q = q.Where(a => a.ApplicationId == cid);
        if (!string.IsNullOrEmpty(status)) q = q.Where(a => a.Status == status);
        if (!string.IsNullOrEmpty(type)) q = q.Where(a => a.Type == type);
        return await q.ExecuteAffrowsAsync(ct);
    }

    public async ValueTask<long> RevokeByApplicationIdAsync(string id, CancellationToken ct)
    {
        if (!long.TryParse(id, out var aid)) return 0;
        return await _db.Update<OidcAuthorization>()
            .Set(a => a.Status, OpenIddictConstants.Statuses.Revoked)
            .Where(a => a.ApplicationId == aid)
            .ExecuteAffrowsAsync(ct);
    }

    public async ValueTask<long> RevokeBySubjectAsync(string subject, CancellationToken ct) =>
        await _db.Update<OidcAuthorization>()
            .Set(a => a.Status, OpenIddictConstants.Statuses.Revoked)
            .Where(a => a.Subject == subject)
            .ExecuteAffrowsAsync(ct);

    public ValueTask SetApplicationIdAsync(OidcAuthorization a, string? id, CancellationToken ct) { a.ApplicationId = long.TryParse(id, out var lid) ? lid : null; return default; }
    public ValueTask SetCreationDateAsync(OidcAuthorization a, DateTimeOffset? d, CancellationToken ct) { a.CreationDate = d?.UtcDateTime; return default; }
    public ValueTask SetExpirationDateAsync(OidcAuthorization a, DateTimeOffset? d, CancellationToken ct) { a.ExpirationDate = d?.UtcDateTime; return default; }
    public ValueTask SetStatusAsync(OidcAuthorization a, string? v, CancellationToken ct) { a.Status = v; return default; }
    public ValueTask SetSubjectAsync(OidcAuthorization a, string? v, CancellationToken ct) { a.Subject = v; return default; }
    public ValueTask SetTypeAsync(OidcAuthorization a, string? v, CancellationToken ct) { a.Type = v; return default; }
    public ValueTask SetScopesAsync(OidcAuthorization a, ImmutableArray<string> v, CancellationToken ct) { a.Scopes = v.IsDefaultOrEmpty ? null : JsonSerializer.Serialize(v); return default; }
    public ValueTask SetPropertiesAsync(OidcAuthorization a, ImmutableDictionary<string, JsonElement> v, CancellationToken ct) { a.Properties = v.Count > 0 ? JsonSerializer.Serialize(v) : null; return default; }

    public async ValueTask UpdateAsync(OidcAuthorization a, CancellationToken ct) =>
        await _db.Update<OidcAuthorization>().SetSource(a).ExecuteAffrowsAsync(ct);

    public ValueTask PopulateAsync(OidcAuthorization a, OpenIddictAuthorizationDescriptor d, CancellationToken ct)
    { a.Subject = d.Subject; a.Type = d.Type; a.Status = d.Status; return default; }

    public ValueTask PopulateAsync(OpenIddictAuthorizationDescriptor d, OidcAuthorization a, CancellationToken ct)
    { d.Subject = a.Subject; d.Type = a.Type; d.Status = a.Status; return default; }
}
