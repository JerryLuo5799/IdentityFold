using System.Collections.Immutable;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.Json;
using FreeSql;
using IdentityFold.Infrastructure.OpenIddict.Entities;
using IdentityFold.Infrastructure.Persistence;
using Microsoft.IdentityModel.Tokens;
using OpenIddict.Abstractions;

namespace IdentityFold.Infrastructure.OpenIddict.Stores;

public class FreeSqlApplicationStore : IOpenIddictApplicationStore<OidcApplication>
{
    private readonly IFreeSql _db;
    public FreeSqlApplicationStore(IFreeSql db) => _db = db;

    public ValueTask<long> CountAsync(CancellationToken ct) =>
        new(_db.Select<OidcApplication>().CountAsync(ct));
    public ValueTask<long> CountAsync<TResult>(Func<IQueryable<OidcApplication>, IQueryable<TResult>> q, CancellationToken ct) =>
        throw new NotSupportedException();

    public async ValueTask CreateAsync(OidcApplication app, CancellationToken ct)
    {
        app.Id = SnowflakeIdGenerator.NextId();
        await _db.Insert(app).ExecuteAffrowsAsync(ct);
    }

    public async ValueTask DeleteAsync(OidcApplication app, CancellationToken ct) =>
        await _db.Delete<OidcApplication>(app.Id).ExecuteAffrowsAsync(ct);

    public ValueTask<OidcApplication?> FindByClientIdAsync(string id, CancellationToken ct) =>
        new(_db.Select<OidcApplication>().Where(a => a.ClientId == id).FirstAsync(ct));

    public ValueTask<OidcApplication?> FindByIdAsync(string id, CancellationToken ct) =>
        long.TryParse(id, out var lid)
            ? new(_db.Select<OidcApplication>().Where(a => a.Id == lid).FirstAsync(ct))
            : new((OidcApplication?)null);

    public async IAsyncEnumerable<OidcApplication> FindByPostLogoutRedirectUriAsync(
        string uri, [EnumeratorCancellation] CancellationToken ct)
    {
        var list = await _db.Select<OidcApplication>()
            .Where(a => a.PostLogoutRedirectUris != null && a.PostLogoutRedirectUris.Contains(uri))
            .ToListAsync(ct);
        foreach (var a in list) yield return a;
    }

    public async IAsyncEnumerable<OidcApplication> FindByRedirectUriAsync(
        string uri, [EnumeratorCancellation] CancellationToken ct)
    {
        var list = await _db.Select<OidcApplication>()
            .Where(a => a.RedirectUris != null && a.RedirectUris.Contains(uri))
            .ToListAsync(ct);
        foreach (var a in list) yield return a;
    }

    public ValueTask<string?> GetApplicationTypeAsync(OidcApplication a, CancellationToken ct) => new(a.ApplicationType);
    public ValueTask<string?> GetClientIdAsync(OidcApplication a, CancellationToken ct) => new(a.ClientId);
    public ValueTask<string?> GetClientSecretAsync(OidcApplication a, CancellationToken ct) => new(a.ClientSecret);
    public ValueTask<string?> GetClientTypeAsync(OidcApplication a, CancellationToken ct) => new(a.ClientType);
    public ValueTask<string?> GetConsentTypeAsync(OidcApplication a, CancellationToken ct) => new(a.ConsentType);
    public ValueTask<string?> GetDisplayNameAsync(OidcApplication a, CancellationToken ct) => new(a.DisplayName);
    public ValueTask<string?> GetIdAsync(OidcApplication a, CancellationToken ct) => new(a.Id.ToString(CultureInfo.InvariantCulture));

    public ValueTask<JsonWebKeySet?> GetJsonWebKeySetAsync(OidcApplication a, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(a.JsonWebKeySet)) return new((JsonWebKeySet?)null);
        return new(new JsonWebKeySet(a.JsonWebKeySet));
    }

    public ValueTask<ImmutableDictionary<CultureInfo, string>> GetDisplayNamesAsync(OidcApplication a, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(a.DisplayNames)) return new(ImmutableDictionary<CultureInfo, string>.Empty);
        var d = JsonSerializer.Deserialize<Dictionary<string, string>>(a.DisplayNames) ?? new();
        return new(d.ToImmutableDictionary(kv => CultureInfo.GetCultureInfo(kv.Key), kv => kv.Value));
    }

    public ValueTask<ImmutableArray<string>> GetPermissionsAsync(OidcApplication a, CancellationToken ct) =>
        new(string.IsNullOrEmpty(a.Permissions) ? ImmutableArray<string>.Empty : JsonSerializer.Deserialize<ImmutableArray<string>>(a.Permissions));

    public ValueTask<ImmutableArray<string>> GetPostLogoutRedirectUrisAsync(OidcApplication a, CancellationToken ct) =>
        new(string.IsNullOrEmpty(a.PostLogoutRedirectUris) ? ImmutableArray<string>.Empty : JsonSerializer.Deserialize<ImmutableArray<string>>(a.PostLogoutRedirectUris));

    public ValueTask<ImmutableDictionary<string, JsonElement>> GetPropertiesAsync(OidcApplication a, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(a.Properties)) return new(ImmutableDictionary<string, JsonElement>.Empty);
        return new(JsonSerializer.Deserialize<ImmutableDictionary<string, JsonElement>>(a.Properties) ?? ImmutableDictionary<string, JsonElement>.Empty);
    }

    public ValueTask<ImmutableArray<string>> GetRedirectUrisAsync(OidcApplication a, CancellationToken ct) =>
        new(string.IsNullOrEmpty(a.RedirectUris) ? ImmutableArray<string>.Empty : JsonSerializer.Deserialize<ImmutableArray<string>>(a.RedirectUris));

    public ValueTask<ImmutableArray<string>> GetRequirementsAsync(OidcApplication a, CancellationToken ct) =>
        new(string.IsNullOrEmpty(a.Requirements) ? ImmutableArray<string>.Empty : JsonSerializer.Deserialize<ImmutableArray<string>>(a.Requirements));

    public ValueTask<ImmutableDictionary<string, string>> GetSettingsAsync(OidcApplication a, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(a.Settings)) return new(ImmutableDictionary<string, string>.Empty);
        return new(JsonSerializer.Deserialize<ImmutableDictionary<string, string>>(a.Settings) ?? ImmutableDictionary<string, string>.Empty);
    }

    public ValueTask<OidcApplication> InstantiateAsync(CancellationToken ct) => new(new OidcApplication());

    public async IAsyncEnumerable<OidcApplication> ListAsync(int? count, int? offset, [EnumeratorCancellation] CancellationToken ct)
    {
        var q = _db.Select<OidcApplication>().OrderBy(a => a.Id);
        if (offset.HasValue) q = q.Skip(offset.Value);
        if (count.HasValue) q = q.Take(count.Value);
        foreach (var a in await q.ToListAsync(ct)) yield return a;
    }

    public async IAsyncEnumerable<TResult> ListAsync<TState, TResult>(
        Func<IQueryable<OidcApplication>, TState, IQueryable<TResult>> q, TState state,
        [EnumeratorCancellation] CancellationToken ct) { yield break; }

    public async ValueTask<TResult> GetAsync<TState, TResult>(
        Func<IQueryable<OidcApplication>, TState, IQueryable<TResult>> query, TState state, CancellationToken ct)
    {
        var result = await query(_db.Select<OidcApplication>().AsQueryable(), state).FirstOrDefaultAsync(ct);
        return result!;
    }

    public ValueTask SetApplicationTypeAsync(OidcApplication a, string? v, CancellationToken ct) { a.ApplicationType = v; return default; }
    public ValueTask SetClientIdAsync(OidcApplication a, string? v, CancellationToken ct) { a.ClientId = v; return default; }
    public ValueTask SetClientSecretAsync(OidcApplication a, string? v, CancellationToken ct) { a.ClientSecret = v; return default; }
    public ValueTask SetClientTypeAsync(OidcApplication a, string? v, CancellationToken ct) { a.ClientType = v; return default; }
    public ValueTask SetConsentTypeAsync(OidcApplication a, string? v, CancellationToken ct) { a.ConsentType = v; return default; }
    public ValueTask SetDisplayNameAsync(OidcApplication a, string? v, CancellationToken ct) { a.DisplayName = v; return default; }

    public ValueTask SetJsonWebKeySetAsync(OidcApplication a, JsonWebKeySet? v, CancellationToken ct)
    { a.JsonWebKeySet = v?.ToJson(); return default; }

    public ValueTask SetDisplayNamesAsync(OidcApplication a, ImmutableDictionary<CultureInfo, string> names, CancellationToken ct)
    { a.DisplayNames = names.Count > 0 ? JsonSerializer.Serialize(names.ToDictionary(kv => kv.Key.Name, kv => kv.Value)) : null; return default; }

    public ValueTask SetPermissionsAsync(OidcApplication a, ImmutableArray<string> v, CancellationToken ct)
    { a.Permissions = v.IsDefaultOrEmpty ? null : JsonSerializer.Serialize(v); return default; }

    public ValueTask SetPostLogoutRedirectUrisAsync(OidcApplication a, ImmutableArray<string> v, CancellationToken ct)
    { a.PostLogoutRedirectUris = v.IsDefaultOrEmpty ? null : JsonSerializer.Serialize(v); return default; }

    public ValueTask SetPropertiesAsync(OidcApplication a, ImmutableDictionary<string, JsonElement> v, CancellationToken ct)
    { a.Properties = v.Count > 0 ? JsonSerializer.Serialize(v) : null; return default; }

    public ValueTask SetRedirectUrisAsync(OidcApplication a, ImmutableArray<string> v, CancellationToken ct)
    { a.RedirectUris = v.IsDefaultOrEmpty ? null : JsonSerializer.Serialize(v); return default; }

    public ValueTask SetRequirementsAsync(OidcApplication a, ImmutableArray<string> v, CancellationToken ct)
    { a.Requirements = v.IsDefaultOrEmpty ? null : JsonSerializer.Serialize(v); return default; }

    public ValueTask SetSettingsAsync(OidcApplication a, ImmutableDictionary<string, string> v, CancellationToken ct)
    { a.Settings = v.Count > 0 ? JsonSerializer.Serialize(v) : null; return default; }

    public async ValueTask UpdateAsync(OidcApplication app, CancellationToken ct) =>
        await _db.Update<OidcApplication>().SetSource(app).ExecuteAffrowsAsync(ct);

    public ValueTask PopulateAsync(OidcApplication a, OpenIddictApplicationDescriptor d, CancellationToken ct)
    { a.ClientId = d.ClientId; a.ClientSecret = d.ClientSecret; a.ClientType = d.ClientType; a.ConsentType = d.ConsentType; a.DisplayName = d.DisplayName; a.ApplicationType = d.ApplicationType; return default; }

    public ValueTask PopulateAsync(OpenIddictApplicationDescriptor d, OidcApplication a, CancellationToken ct)
    { d.ClientId = a.ClientId; d.ClientSecret = a.ClientSecret; d.ClientType = a.ClientType; d.ConsentType = a.ConsentType; d.DisplayName = a.DisplayName; d.ApplicationType = a.ApplicationType; return default; }
}
