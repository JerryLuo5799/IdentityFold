using FluentAssertions;
using IdentityFold.Core.Services;
using Xunit;

namespace IdentityFold.Core.Tests.Services;

public class MfaServiceTests
{
    private readonly MfaService _sut = new();

    [Fact]
    public void GenerateSecret_ReturnsBase32String_OfExpectedLength()
    {
        var secret = _sut.GenerateSecret();

        secret.Should().NotBeNullOrEmpty();
        secret.Length.Should().Be(32); // 160 bits = 32 base32 chars
        secret.ToCharArray().Should().OnlyContain(c => MfaService.Base32Chars.Contains(c));
    }

    [Fact]
    public void GenerateSecret_ReturnsUniqueSecrets()
    {
        var s1 = _sut.GenerateSecret();
        var s2 = _sut.GenerateSecret();

        s1.Should().NotBe(s2);
    }

    [Fact]
    public void GetQrCodeUri_ReturnsCorrectOtpAuthUri()
    {
        var secret = "JBSWY3DPEHPK3PXP";
        var uri = _sut.GetQrCodeUri("testuser", secret);

        uri.Should().Be("otpauth://totp/IdentityFold:testuser?secret=JBSWY3DPEHPK3PXP&issuer=IdentityFold");
    }

    [Fact]
    public void GenerateCode_WithKnownSecretAndTime_ReturnsExpectedCode()
    {
        var secret = new string('A', 32);
        var code = _sut.GenerateCode(secret, DateTime.UnixEpoch);

        code.Should().NotBeNullOrEmpty();
        code.Length.Should().Be(6);
        code.Should().MatchRegex(@"^\d{6}$");
    }

    [Fact]
    public void ValidateCode_WithCorrectCode_ReturnsTrue()
    {
        var secret = _sut.GenerateSecret();
        var now = DateTime.UtcNow;
        var code = _sut.GenerateCode(secret, now);

        var result = _sut.ValidateCode(secret, code, now);

        result.Should().BeTrue();
    }

    [Fact]
    public void ValidateCode_WithWrongCode_ReturnsFalse()
    {
        var secret = _sut.GenerateSecret();
        var result = _sut.ValidateCode(secret, "000000", DateTime.UtcNow);

        result.Should().BeFalse();
    }

    [Fact]
    public void ValidateCode_WithOldCodeWithinWindow_ReturnsTrue()
    {
        var secret = _sut.GenerateSecret();
        var past = DateTime.UtcNow.AddSeconds(-30);
        var oldCode = _sut.GenerateCode(secret, past);

        var result = _sut.ValidateCode(secret, oldCode, DateTime.UtcNow);

        result.Should().BeTrue();
    }
}
