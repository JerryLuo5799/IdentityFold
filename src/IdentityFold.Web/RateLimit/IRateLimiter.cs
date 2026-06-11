namespace IdentityFold.Web.RateLimit;

public interface IRateLimiter
{
    /// <summary>
    /// Checks if the operation is allowed. If allowed, increments the counter.
    /// </summary>
    /// <param name="key">Unique key for the rate limit bucket (e.g., IP address or username)</param>
    /// <param name="maxAttempts">Maximum allowed attempts within the window</param>
    /// <param name="window">Time window for the rate limit</param>
    /// <returns>True if the operation is allowed, false if rate limited</returns>
    Task<bool> IsAllowedAsync(string key, int maxAttempts, TimeSpan window);
}
