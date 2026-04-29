using FluentAssertions;
using IdentityFold.Domain.Entities;
using IdentityFold.Domain.Enums;
using IdentityFold.Domain.Exceptions;
using Xunit;

namespace IdentityFold.UnitTests.Domain;

public class OidcClientTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateOidcClient()
    {
        var name = "测试应用";
        var clientId = "test-app";
        var description = "测试应用描述";

        var client = OidcClient.Create(name, clientId, description);

        client.Should().NotBeNull();
        client.Name.Should().Be(name);
        client.ClientId.Should().Be(clientId);
        client.Description.Should().Be(description);
        client.Status.Should().Be(OidcClientStatus.Active);
        client.ClientSecret.Should().NotBeNullOrEmpty();
        client.Id.Should().NotBeEmpty();
        client.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Create_WithEmptyName_ShouldThrowDomainException()
    {
        var act = () => OidcClient.Create("", "test-app", null);

        act.Should().Throw<DomainException>()
            .WithMessage("应用名称不能为空");
    }

    [Fact]
    public void Create_WithWhitespaceName_ShouldThrowDomainException()
    {
        var act = () => OidcClient.Create("   ", "test-app", null);

        act.Should().Throw<DomainException>()
            .WithMessage("应用名称不能为空");
    }

    [Fact]
    public void Create_WithNameExceedingMaxLength_ShouldThrowDomainException()
    {
        var longName = new string('a', 101);

        var act = () => OidcClient.Create(longName, "test-app", null);

        act.Should().Throw<DomainException>()
            .WithMessage("应用名称长度不能超过100个字符");
    }

    [Fact]
    public void Create_WithEmptyClientId_ShouldThrowDomainException()
    {
        var act = () => OidcClient.Create("测试应用", "", null);

        act.Should().Throw<DomainException>()
            .WithMessage("客户端ID不能为空");
    }

    [Fact]
    public void Create_WithWhitespaceClientId_ShouldThrowDomainException()
    {
        var act = () => OidcClient.Create("测试应用", "   ", null);

        act.Should().Throw<DomainException>()
            .WithMessage("客户端ID不能为空");
    }

    [Fact]
    public void Create_WithClientIdExceedingMaxLength_ShouldThrowDomainException()
    {
        var longClientId = new string('b', 101);

        var act = () => OidcClient.Create("测试应用", longClientId, null);

        act.Should().Throw<DomainException>()
            .WithMessage("客户端ID长度不能超过100个字符");
    }

    [Fact]
    public void Create_WithDescriptionExceedingMaxLength_ShouldThrowDomainException()
    {
        var longDescription = new string('c', 501);

        var act = () => OidcClient.Create("测试应用", "test-app", longDescription);

        act.Should().Throw<DomainException>()
            .WithMessage("应用描述长度不能超过500个字符");
    }

    [Fact]
    public void Create_ShouldGenerateUniqueClientSecrets()
    {
        var client1 = OidcClient.Create("应用1", "app-1", null);
        var client2 = OidcClient.Create("应用2", "app-2", null);

        client1.ClientSecret.Should().NotBe(client2.ClientSecret);
    }

    [Fact]
    public void Disable_ShouldSetStatusToDisabled()
    {
        var client = OidcClient.Create("测试应用", "test-app", "desc");

        client.Disable();

        client.Status.Should().Be(OidcClientStatus.Disabled);
        client.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void Enable_ShouldSetStatusToActive()
    {
        var client = OidcClient.Create("测试应用", "test-app", "desc");
        client.Disable();

        client.Enable();

        client.Status.Should().Be(OidcClientStatus.Active);
        client.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void SetRedirectUris_WithValidUris_ShouldSetUris()
    {
        var client = OidcClient.Create("测试应用", "test-app", null);
        var uris = new[] { "https://example.com/callback", "https://app.example.com/auth" };

        client.SetRedirectUris(uris);

        client.RedirectUris.Should().BeEquivalentTo(uris);
        client.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void SetRedirectUris_WithInvalidUri_ShouldThrowDomainException()
    {
        var client = OidcClient.Create("测试应用", "test-app", null);
        var uris = new[] { "not-a-valid-uri" };

        var act = () => client.SetRedirectUris(uris);

        act.Should().Throw<DomainException>()
            .WithMessage("无效的重定向URI: not-a-valid-uri");
    }

    [Fact]
    public void SetRedirectUris_WithMixedValidAndInvalid_ShouldThrowDomainException()
    {
        var client = OidcClient.Create("测试应用", "test-app", null);
        var uris = new[] { "https://example.com/callback", "invalid" };

        var act = () => client.SetRedirectUris(uris);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void SetRedirectUris_WithRelativeUri_ShouldThrowDomainException()
    {
        var client = OidcClient.Create("测试应用", "test-app", null);

        var act = () => client.SetRedirectUris("/callback");

        act.Should().Throw<DomainException>();
    }
}
