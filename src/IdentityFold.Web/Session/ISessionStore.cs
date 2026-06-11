namespace IdentityFold.Web.Session;

public interface ISessionStore
{
    Task CreateAsync(UserSession session, TimeSpan expiry);
    Task<UserSession?> GetAsync(string sessionId);
    Task<IReadOnlyList<UserSession>> GetByUserAsync(long userId);
    Task DeleteAsync(string sessionId);
    Task DeleteByUserAsync(long userId, string? exceptSessionId = null);
}
