using System.Net.Http.Json;
using System.Text.Json;
using IdentityFold.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;

namespace IdentityFold.Infrastructure.ExternalServices;

public class GitHubLoginProvider : ISocialLoginProvider
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public string ProviderName => "GitHub";

    public GitHubLoginProvider(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<SocialLoginResult> LoginAsync(SocialLoginRequest request, CancellationToken ct = default)
    {
        var clientId = _configuration["Social:GitHub:ClientId"];
        var clientSecret = _configuration["Social:GitHub:ClientSecret"];

        if (string.IsNullOrEmpty(clientId) || string.IsNullOrEmpty(clientSecret))
            return new SocialLoginResult(false, null, "GitHub configuration missing");

        try
        {
            // Get access token
            var tokenUrl = "https://github.com/login/oauth/access_token";
            var tokenRequest = new
            {
                client_id = clientId,
                client_secret = clientSecret,
                code = request.Code
            };

            var requestMessage = new HttpRequestMessage(HttpMethod.Post, tokenUrl);
            requestMessage.Content = JsonContent.Create(tokenRequest);
            requestMessage.Headers.Add("Accept", "application/json");

            var tokenResponse = await _httpClient.SendAsync(requestMessage, ct);
            var tokenResult = await tokenResponse.Content.ReadFromJsonAsync<JsonElement>(ct);

            var accessToken = tokenResult.GetProperty("access_token").GetString();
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
        try
        {
            var requestMessage = new HttpRequestMessage(HttpMethod.Get, "https://api.github.com/user");
            requestMessage.Headers.Add("Authorization", $"Bearer {accessToken}");
            requestMessage.Headers.Add("User-Agent", "IdentityFold");

            var response = await _httpClient.SendAsync(requestMessage, ct);
            var userInfo = await response.Content.ReadFromJsonAsync<JsonElement>(ct);

            return new SocialUserInfo(
                OpenId: userInfo.GetProperty("id").GetInt64().ToString(),
                UnionId: null,
                Nickname: userInfo.GetProperty("login").GetString(),
                Avatar: userInfo.GetProperty("avatar_url").GetString(),
                Email: userInfo.GetProperty("email").GetString(),
                Phone: null
            );
        }
        catch
        {
            return null;
        }
    }
}
