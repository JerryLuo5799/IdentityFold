using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Domain.Entities;

namespace IdentityFold.IntegrationTests;

public class InMemoryUserRepository : IUserRepository
{
    private readonly List<User> _users = new();

    public Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default)
    {
        return Task.FromResult(_users.Any(u => u.Email == email));
    }

    public Task<Guid> InsertAsync(User user, CancellationToken ct = default)
    {
        _users.Add(user);
        return Task.FromResult(user.Id);
    }

    public Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return Task.FromResult(_users.FirstOrDefault(u => u.Id == id));
    }

    public Task<(List<User> Users, int Total)> GetPagedAsync(int page, int pageSize, string? keyword, CancellationToken ct = default)
    {
        var query = _users.AsQueryable();
        if (!string.IsNullOrEmpty(keyword))
        {
            query = query.Where(u => u.Username.Contains(keyword) || u.Email.Contains(keyword));
        }
        var total = query.Count();
        var users = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        return Task.FromResult((users, total));
    }

    public Task UpdateAsync(User user, CancellationToken ct = default)
    {
        var existing = _users.FirstOrDefault(u => u.Id == user.Id);
        if (existing != null)
        {
            var index = _users.IndexOf(existing);
            _users[index] = user;
        }
        return Task.CompletedTask;
    }
}
