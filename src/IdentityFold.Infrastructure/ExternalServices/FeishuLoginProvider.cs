using System.Net.Http.Json;
using System.Text.Json;
using IdentityFold.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;

namespace IdentityFold.Infrastructure.ExternalServices;

public class FeishuLoginProvider : ISocialLoginProvider
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public string ProviderName => "Feishu";

    public FeishuLoginProvider(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<SocialLoginResult> LoginAsync(SocialLoginRequest request, CancellationToken ct = default)
    {
        var appId = _configuration["Social:Feishu:AppId"];
        var appSecret = _configuration["Social:Feishu:AppSecret"];

        if (string.IsNullOrEmpty(appId) || string.IsNullOrEmpty(appSecret))
            return new SocialLoginResult(false, null, "Feishu configuration missing");

        try
        {
            // Get access token
            var tokenUrl = "https://open.feishu.cn/open-apis/auth/v3/tenant_access_token/internal";
            var tokenRequest = new { app_id = appId, app_secret = appSecret };
            var tokenResponse = await _httpClient.PostAsJsonAsync(tokenUrl, tokenRequest, ct);
            var tokenResult = await tokenResponse.Content.ReadFromJsonAsync<JsonElement>(ct);

            var accessToken = tokenResult.GetProperty("tenant_access_token").GetString();
            if (string.IsNullOrEmpty(accessToken))
                return new SocialLoginResult(false, null, "Failed to get access token");

            // Get user info using auth code
            var userInfoUrl = "https://open.feishu.cn/open-apis/authen/v1/oidc/access_token";
            var userInfoRequest = new { grant_type = "authorization_code", code = request.Code };
            var userInfoResponse = await _httpClient.PostAsJsonAsync(userInfoUrl, userInfoRequest, ct);
            var userInfo = await userInfoResponse.Content.ReadFromJsonAsync<JsonElement>(ct);

            return new SocialLoginResult(true, accessToken, null);
        }
        catch (Exception ex)
        {
            return new SocialLoginResult(false, null, ex.Message);
        }
    }

    public async Task<SocialUserInfo?> GetUserInfoAsync(string accessToken, CancellationToken ct = default)
    {
        return await Task.FromResult<SocialUserInfo?>(null);
    }
}
