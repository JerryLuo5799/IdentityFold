using System.Net.Http.Json;
using System.Text.Json;
using IdentityFold.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;

namespace IdentityFold.Infrastructure.ExternalServices;

public class WeComLoginProvider : ISocialLoginProvider
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public string ProviderName => "WeCom";

    public WeComLoginProvider(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<SocialLoginResult> LoginAsync(SocialLoginRequest request, CancellationToken ct = default)
    {
        var corpId = _configuration["Social:WeCom:CorpId"];
        var corpSecret = _configuration["Social:WeCom:CorpSecret"];

        if (string.IsNullOrEmpty(corpId) || string.IsNullOrEmpty(corpSecret))
            return new SocialLoginResult(false, null, "WeCom configuration missing");

        try
        {
            // Get access token
            var tokenUrl = $"https://qyapi.weixin.qq.com/cgi-bin/gettoken?corpid={corpId}&corpsecret={corpSecret}";
            var tokenResponse = await _httpClient.GetFromJsonAsync<JsonElement>(tokenUrl, ct);

            var accessToken = tokenResponse.GetProperty("access_token").GetString();
            if (string.IsNullOrEmpty(accessToken))
                return new SocialLoginResult(false, null, "Failed to get access token");

            // Get user info using auth code
            var userInfoUrl = $"https://qyapi.weixin.qq.com/cgi-bin/user/getuserinfo?access_token={accessToken}&code={request.Code}";
            var userInfoResponse = await _httpClient.GetFromJsonAsync<JsonElement>(userInfoUrl, ct);

            var userId = userInfoResponse.GetProperty("UserId").GetString();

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
