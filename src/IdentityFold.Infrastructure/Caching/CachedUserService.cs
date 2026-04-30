using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Domain.Entities;
using Microsoft.Extensions.Caching.Memory;

namespace IdentityFold.Infrastructure.Caching;

public class CachedUserService : IUserRepository
{
    private readonly IUserRepository _decorated;
    private readonly IMemoryCache _cache;
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

    public CachedUserService(IUserRepository decorated, IMemoryCache cache)
    {
        _decorated = decorated;
        _cache = cache;
    }

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default)
    {
        var cacheKey = $"user_exists_{email}";
        if (_cache.TryGetValue(cacheKey, out bool exists))
            return exists;

        exists = await _decorated.ExistsByEmailAsync(email, ct);
        _cache.Set(cacheKey, exists, CacheDuration);
        return exists;
    }

    public async Task<Guid> InsertAsync(User user, CancellationToken ct = default)
    {
        var result = await _decorated.InsertAsync(user, ct);
        _cache.Remove($"user_exists_{user.Email}");
        _cache.Remove($"user_{result}");
        return result;
    }

    public async Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var cacheKey = $"user_{id}";
        if (_cache.TryGetValue(cacheKey, out User? user))
            return user;

        user = await _decorated.GetByIdAsync(id, ct);
        if (user != null)
            _cache.Set(cacheKey, user, CacheDuration);
        return user;
    }

    public async Task<(List<User> Users, int Total)> GetPagedAsync(int page, int pageSize, string? keyword, CancellationToken ct = default)
    {
        // Don't cache paged results as they change frequently
        return await _decorated.GetPagedAsync(page, pageSize, keyword, ct);
    }

    public async Task UpdateAsync(User user, CancellationToken ct = default)
    {
        await _decorated.UpdateAsync(user, ct);
        _cache.Remove($"user_{user.Id}");
        _cache.Remove($"user_exists_{user.Email}");
    }
}
