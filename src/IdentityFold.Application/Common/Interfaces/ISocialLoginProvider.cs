namespace IdentityFold.Application.Common.Interfaces;

public interface ISocialLoginProvider
{
    string ProviderName { get; }
    Task<SocialLoginResult> LoginAsync(SocialLoginRequest request, CancellationToken ct = default);
    Task<SocialUserInfo?> GetUserInfoAsync(string accessToken, CancellationToken ct = default);
}

public record SocialLoginRequest(
    string Code,
    string? RedirectUri
);

public record SocialLoginResult(
    bool Success,
    string? AccessToken,
    string? ErrorMessage
);

public record SocialUserInfo(
    string OpenId,
    string? UnionId,
    string? Nickname,
    string? Avatar,
    string? Email,
    string? Phone
);
