using FastEndpoints;
using IdentityFold.Application.Common.Interfaces;
using MediatR;

namespace IdentityFold.Api.Endpoints.v1.Auth;

public class SocialLoginEndpoint : Endpoint<SocialLoginRequest, SocialLoginResponse>
{
    private readonly IEnumerable<ISocialLoginProvider> _providers;

    public SocialLoginEndpoint(IEnumerable<ISocialLoginProvider> providers)
    {
        _providers = providers;
    }

    public override void Configure()
    {
        Post("/api/v1/auth/social-login");
        AllowAnonymous();
    }

    public override async Task HandleAsync(SocialLoginRequest req, CancellationToken ct)
    {
        var provider = _providers.FirstOrDefault(p => 
            p.ProviderName.Equals(req.Provider, StringComparison.OrdinalIgnoreCase));

        if (provider == null)
        {
            AddError($"不支持的登录方式: {req.Provider}");
            await Send.ErrorsAsync(cancellation: ct);
            return;
        }

        var result = await provider.LoginAsync(
            new Application.Common.Interfaces.SocialLoginRequest(req.Code, req.RedirectUri), ct);

        if (!result.Success)
        {
            AddError(result.ErrorMessage ?? "社交登录失败");
            await Send.ErrorsAsync(cancellation: ct);
            return;
        }

        // Get user info from social provider
        var userInfo = await provider.GetUserInfoAsync(result.AccessToken!, ct);

        await Send.OkAsync(new SocialLoginResponse
        {
            Success = true,
            Provider = req.Provider,
            AccessToken = result.AccessToken,
            UserInfo = userInfo != null ? new SocialUserInfoDto
            {
                OpenId = userInfo.OpenId,
                Nickname = userInfo.Nickname,
                Avatar = userInfo.Avatar,
                Email = userInfo.Email
            } : null
        }, ct);
    }
}

public class SocialLoginRequest
{
    public string Provider { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? RedirectUri { get; set; }
}

public class SocialLoginResponse
{
    public bool Success { get; set; }
    public string Provider { get; set; } = string.Empty;
    public string? AccessToken { get; set; }
    public SocialUserInfoDto? UserInfo { get; set; }
}

public class SocialUserInfoDto
{
    public string OpenId { get; set; } = string.Empty;
    public string? Nickname { get; set; }
    public string? Avatar { get; set; }
    public string? Email { get; set; }
}
