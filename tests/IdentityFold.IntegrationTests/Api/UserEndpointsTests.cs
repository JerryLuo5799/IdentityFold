using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using IdentityFold.Api.Endpoints.v1.Users;
using Xunit;

namespace IdentityFold.IntegrationTests.Api;

public class UserEndpointsTests : IClassFixture<TestFixture>
{
    private readonly HttpClient _client;

    public UserEndpointsTests(TestFixture fixture)
    {
        _client = fixture.CreateClient();
    }

    [Fact]
    public async Task CreateUser_ShouldReturnCreated()
    {
        var request = new CreateUserRequest
        {
            Username = "testuser",
            Email = "test@example.com",
            Phone = "13800138000"
        };

        var response = await _client.PostAsJsonAsync("/api/v1/users", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<CreateUserResponse>();
        result.Should().NotBeNull();
        result!.Id.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetUser_ShouldReturnUser()
    {
        var createRequest = new CreateUserRequest
        {
            Username = "testuser2",
            Email = "test2@example.com",
            Phone = "13800138001"
        };
        var createResponse = await _client.PostAsJsonAsync("/api/v1/users", createRequest);
        var created = await createResponse.Content.ReadFromJsonAsync<CreateUserResponse>();

        var response = await _client.GetAsync($"/api/v1/users/{created!.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var user = await response.Content.ReadFromJsonAsync<GetUserResponse>();
        user.Should().NotBeNull();
        user!.Username.Should().Be("testuser2");
        user.Email.Should().Be("test2@example.com");
    }
}
