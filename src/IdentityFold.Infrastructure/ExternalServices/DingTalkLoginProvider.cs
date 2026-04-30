using System.Net.Http.Json;
using System.Text.Json;
using IdentityFold.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;

namespace IdentityFold.Infrastructure.ExternalServices;

public class DingTalkLoginProvider : ISocialLoginProvider
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public string ProviderName => "DingTalk";

    public DingTalkLoginProvider(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<SocialLoginResult> LoginAsync(SocialLoginRequest request, CancellationToken ct = default)
    {
        var appId = _configuration["Social:DingTalk:AppId"];
        var appSecret = _configuration["Social:DingTalk:AppSecret"];

        if (string.IsNullOrEmpty(appId) || string.IsNullOrEmpty(appSecret))
            return new SocialLoginResult(false, null, "DingTalk configuration missing");

        try
        {
            // Get access token
            var tokenUrl = "https://oapi.dingtalk.com/gettoken";
            var tokenResponse = await _httpClient.GetFromJsonAsync<JsonElement>(
                $"{tokenUrl}?appkey={appId}&appsecret={appSecret}", ct);

            var accessToken = tokenResponse.GetProperty("access_token").GetString();
            if (string.IsNullOrEmpty(accessToken))
                return new SocialLoginResult(false, null, "Failed to get access token");

            // Get user info using auth code
            var userInfoUrl = "https://oapi.dingtalk.com/topapi/v2/user/getuserinfo";
            var userInfoRequest = new { code = request.Code };
            var userInfoResponse = await _httpClient.PostAsJsonAsync(userInfoUrl, userInfoRequest, ct);
            var userInfo = await userInfoResponse.Content.ReadFromJsonAsync<JsonElement>(ct);

            var userId = userInfo.GetProperty("result").GetProperty("userid").GetString();

            return new SocialLoginResult(true, accessToken, null);
        }
        catch (Exception ex)
        {
            return new SocialLoginResult(false, null, ex.Message);
        }
    }

    public async Task<SocialUserInfo?> GetUserInfoAsync(string accessToken, CancellationToken ct = default)
    {
        // Implementation for getting user info from DingTalk
        return await Task.FromResult<SocialUserInfo?>(null);
    }
}
