using System.Net.Http.Json;
using System.Text.Json;
using IdentityFold.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;

namespace IdentityFold.Infrastructure.ExternalServices;

public class WeChatLoginProvider : ISocialLoginProvider
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public string ProviderName => "WeChat";

    public WeChatLoginProvider(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<SocialLoginResult> LoginAsync(SocialLoginRequest request, CancellationToken ct = default)
    {
        var appId = _configuration["Social:WeChat:AppId"];
        var appSecret = _configuration["Social:WeChat:AppSecret"];

        if (string.IsNullOrEmpty(appId) || string.IsNullOrEmpty(appSecret))
            return new SocialLoginResult(false, null, "WeChat configuration missing");

        try
        {
            // Get access token
            var tokenUrl = $"https://api.weixin.qq.com/sns/oauth2/access_token?appid={appId}&secret={appSecret}&code={request.Code}&grant_type=authorization_code";
            var tokenResponse = await _httpClient.GetFromJsonAsync<JsonElement>(tokenUrl, ct);

            var accessToken = tokenResponse.GetProperty("access_token").GetString();
            var openId = tokenResponse.GetProperty("openid").GetString();

            if (string.IsNullOrEmpty(accessToken))
                return new SocialLoginResult(false, null, "Failed to get access token");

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
