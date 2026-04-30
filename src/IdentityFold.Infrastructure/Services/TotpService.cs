using System.Security.Cryptography;
using System.Text;
using IdentityFold.Application.Common.Interfaces;

namespace IdentityFold.Infrastructure.Services;

public class TotpService : ITotpService
{
    private const int SecretLength = 20;
    private const int CodeLength = 6;
    private const int Period = 30;

    public string GenerateSecret()
    {
        var bytes = new byte[SecretLength];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(bytes);
        return Base32Encode(bytes);
    }

    public string GenerateCode(string secret)
    {
        var bytes = Base32Decode(secret);
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var counter = timestamp / Period;
        var counterBytes = BitConverter.GetBytes(counter);
        if (BitConverter.IsLittleEndian)
            Array.Reverse(counterBytes);

        using var hmac = new HMACSHA1(bytes);
        var hash = hmac.ComputeHash(counterBytes);
        var offset = hash[^1] & 0x0F;
        var code = ((hash[offset] & 0x7F) << 24) |
                   ((hash[offset + 1] & 0xFF) << 16) |
                   ((hash[offset + 2] & 0xFF) << 8) |
                   (hash[offset + 3] & 0xFF);

        code %= (int)Math.Pow(10, CodeLength);
        return code.ToString().PadLeft(CodeLength, '0');
    }

    public bool VerifyCode(string secret, string code)
    {
        // Check current and adjacent periods to account for clock skew
        for (var i = -1; i <= 1; i++)
        {
            var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds() + (i * Period);
            var counter = timestamp / Period;
            var counterBytes = BitConverter.GetBytes(counter);
            if (BitConverter.IsLittleEndian)
                Array.Reverse(counterBytes);

            var bytes = Base32Decode(secret);
            using var hmac = new HMACSHA1(bytes);
            var hash = hmac.ComputeHash(counterBytes);
            var offset = hash[^1] & 0x0F;
            var computedCode = ((hash[offset] & 0x7F) << 24) |
                              ((hash[offset + 1] & 0xFF) << 16) |
                              ((hash[offset + 2] & 0xFF) << 8) |
                              (hash[offset + 3] & 0xFF);

            computedCode %= (int)Math.Pow(10, CodeLength);
            if (computedCode.ToString().PadLeft(CodeLength, '0') == code)
                return true;
        }
        return false;
    }

    public string GenerateQrCodeUri(string secret, string email, string issuer)
    {
        return $"otpauth://totp/{Uri.EscapeDataString(issuer)}:{Uri.EscapeDataString(email)}?secret={secret}&issuer={Uri.EscapeDataString(issuer)}&digits={CodeLength}&period={Period}";
    }

    private static string Base32Encode(byte[] bytes)
    {
        const string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
        var result = new StringBuilder();
        var bits = 0;
        var value = 0;

        foreach (var b in bytes)
        {
            value = (value << 8) | b;
            bits += 8;
            while (bits >= 5)
            {
                result.Append(alphabet[(value >> (bits - 5)) & 31]);
                bits -= 5;
            }
        }

        if (bits > 0)
            result.Append(alphabet[(value << (5 - bits)) & 31]);

        return result.ToString();
    }

    private static byte[] Base32Decode(string input)
    {
        const string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
        input = input.TrimEnd('=').ToUpper();
        var bytes = new List<byte>();
        var bits = 0;
        var value = 0;

        foreach (var c in input)
        {
            var index = alphabet.IndexOf(c);
            if (index < 0) continue;

            value = (value << 5) | index;
            bits += 5;
            if (bits >= 8)
            {
                bytes.Add((byte)((value >> (bits - 8)) & 255));
                bits -= 8;
            }
        }

        return bytes.ToArray();
    }
}
