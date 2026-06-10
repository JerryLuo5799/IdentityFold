using System.Collections.Immutable;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.Json;
using FreeSql;
using IdentityFold.Infrastructure.OpenIddict.Entities;
using IdentityFold.Infrastructure.Persistence;
using OpenIddict.Abstractions;

namespace IdentityFold.Infrastructure.OpenIddict.Stores;

public class FreeSqlScopeStore : IOpenIddictScopeStore<OidcScope>
{
    private readonly IFreeSql _db;
    public FreeSqlScopeStore(IFreeSql db) => _db = db;

    public ValueTask<long> CountAsync(CancellationToken ct) => new(_db.Select<OidcScope>().CountAsync(ct));
    public ValueTask<long> CountAsync<TResult>(Func<IQueryable<OidcScope>, IQueryable<TResult>> q, CancellationToken ct) => throw new NotSupportedException();

    public async ValueTask CreateAsync(OidcScope scope, CancellationToken ct)
    { scope.Id = SnowflakeIdGenerator.NextId(); await _db.Insert(scope).ExecuteAffrowsAsync(ct); }

    public async ValueTask DeleteAsync(OidcScope scope, CancellationToken ct) =>
        await _db.Delete<OidcScope>(scope.Id).ExecuteAffrowsAsync(ct);

    public ValueTask<OidcScope?> FindByIdAsync(string id, CancellationToken ct) =>
        long.TryParse(id, out var lid) ? new(_db.Select<OidcScope>().Where(s => s.Id == lid).FirstAsync(ct)) : new((OidcScope?)null);

    public ValueTask<OidcScope?> FindByNameAsync(string name, CancellationToken ct) =>
        new(_db.Select<OidcScope>().Where(s => s.Name == name).FirstAsync(ct));

    public async IAsyncEnumerable<OidcScope> FindByNamesAsync(ImmutableArray<string> names, [EnumeratorCancellation] CancellationToken ct)
    { foreach (var s in await _db.Select<OidcScope>().Where(s => names.Contains(s.Name!)).ToListAsync(ct)) yield return s; }

    public async IAsyncEnumerable<OidcScope> FindByResourceAsync(string resource, [EnumeratorCancellation] CancellationToken ct)
    { foreach (var s in await _db.Select<OidcScope>().Where(s => s.Resources != null && s.Resources.Contains(resource)).ToListAsync(ct)) yield return s; }

    public ValueTask<string?> GetDescriptionAsync(OidcScope s, CancellationToken ct) => new(s.Description);
    public ValueTask<string?> GetDisplayNameAsync(OidcScope s, CancellationToken ct) => new(s.DisplayName);
    public ValueTask<string?> GetIdAsync(OidcScope s, CancellationToken ct) => new(s.Id.ToString());
    public ValueTask<string?> GetNameAsync(OidcScope s, CancellationToken ct) => new(s.Name);

    public ValueTask<ImmutableDictionary<CultureInfo, string>> GetDescriptionsAsync(OidcScope s, CancellationToken ct)
    { if (string.IsNullOrEmpty(s.Descriptions)) return new(ImmutableDictionary<CultureInfo, string>.Empty); var d = JsonSerializer.Deserialize<Dictionary<string, string>>(s.Descriptions) ?? new(); return new(d.ToImmutableDictionary(kv => CultureInfo.GetCultureInfo(kv.Key), kv => kv.Value)); }

    public ValueTask<ImmutableDictionary<CultureInfo, string>> GetDisplayNamesAsync(OidcScope s, CancellationToken ct)
    { if (string.IsNullOrEmpty(s.DisplayNames)) return new(ImmutableDictionary<CultureInfo, string>.Empty); var d = JsonSerializer.Deserialize<Dictionary<string, string>>(s.DisplayNames) ?? new(); return new(d.ToImmutableDictionary(kv => CultureInfo.GetCultureInfo(kv.Key), kv => kv.Value)); }

    public ValueTask<ImmutableDictionary<string, JsonElement>> GetPropertiesAsync(OidcScope s, CancellationToken ct)
    { if (string.IsNullOrEmpty(s.Properties)) return new(ImmutableDictionary<string, JsonElement>.Empty); return new(JsonSerializer.Deserialize<ImmutableDictionary<string, JsonElement>>(s.Properties) ?? ImmutableDictionary<string, JsonElement>.Empty); }

    public ValueTask<ImmutableArray<string>> GetResourcesAsync(OidcScope s, CancellationToken ct) =>
        new(string.IsNullOrEmpty(s.Resources) ? ImmutableArray<string>.Empty : JsonSerializer.Deserialize<ImmutableArray<string>>(s.Resources));

    public ValueTask<OidcScope> InstantiateAsync(CancellationToken ct) => new(new OidcScope());

    public async IAsyncEnumerable<OidcScope> ListAsync(int? count, int? offset, [EnumeratorCancellation] CancellationToken ct)
    { var q = _db.Select<OidcScope>().OrderBy(s => s.Id); if (offset.HasValue) q = q.Skip(offset.Value); if (count.HasValue) q = q.Take(count.Value); foreach (var s in await q.ToListAsync(ct)) yield return s; }

    public async IAsyncEnumerable<TResult> ListAsync<TState, TResult>(Func<IQueryable<OidcScope>, TState, IQueryable<TResult>> q, TState state, [EnumeratorCancellation] CancellationToken ct) { yield break; }

    public async ValueTask<TResult> GetAsync<TState, TResult>(
        Func<IQueryable<OidcScope>, TState, IQueryable<TResult>> query, TState state, CancellationToken ct)
    {
        var result = await query(_db.Select<OidcScope>().AsQueryable(), state).FirstOrDefaultAsync(ct);
        return result!;
    }

    public ValueTask SetDescriptionAsync(OidcScope s, string? v, CancellationToken ct) { s.Description = v; return default; }
    public ValueTask SetDisplayNameAsync(OidcScope s, string? v, CancellationToken ct) { s.DisplayName = v; return default; }
    public ValueTask SetNameAsync(OidcScope s, string? v, CancellationToken ct) { s.Name = v; return default; }

    public ValueTask SetDescriptionsAsync(OidcScope s, ImmutableDictionary<CultureInfo, string> v, CancellationToken ct)
    { s.Descriptions = v.Count > 0 ? JsonSerializer.Serialize(v.ToDictionary(kv => kv.Key.Name, kv => kv.Value)) : null; return default; }

    public ValueTask SetDisplayNamesAsync(OidcScope s, ImmutableDictionary<CultureInfo, string> v, CancellationToken ct)
    { s.DisplayNames = v.Count > 0 ? JsonSerializer.Serialize(v.ToDictionary(kv => kv.Key.Name, kv => kv.Value)) : null; return default; }

    public ValueTask SetPropertiesAsync(OidcScope s, ImmutableDictionary<string, JsonElement> v, CancellationToken ct)
    { s.Properties = v.Count > 0 ? JsonSerializer.Serialize(v) : null; return default; }

    public ValueTask SetResourcesAsync(OidcScope s, ImmutableArray<string> v, CancellationToken ct)
    { s.Resources = v.IsDefaultOrEmpty ? null : JsonSerializer.Serialize(v); return default; }

    public async ValueTask UpdateAsync(OidcScope scope, CancellationToken ct) =>
        await _db.Update<OidcScope>().SetSource(scope).ExecuteAffrowsAsync(ct);

    public ValueTask PopulateAsync(OidcScope s, OpenIddictScopeDescriptor d, CancellationToken ct)
    { s.Name = d.Name; s.Description = d.Description; s.DisplayName = d.DisplayName; return default; }

    public ValueTask PopulateAsync(OpenIddictScopeDescriptor d, OidcScope s, CancellationToken ct)
    { d.Name = s.Name; d.Description = s.Description; d.DisplayName = s.DisplayName; return default; }
}
