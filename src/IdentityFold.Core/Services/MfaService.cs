using System.Security.Cryptography;
using System.Text;
using IdentityFold.Core.Interfaces.Services;

namespace IdentityFold.Core.Services;

public class MfaService : IMfaService
{
    public const string Base32Chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
    private const int SecretLength = 32; // 160 bits
    private const int CodeDigits = 6;
    private const int TimeStep = 30;
    private const int ValidationWindow = 1; // ±1 steps

    public string GenerateSecret()
    {
        var bytes = new byte[SecretLength * 5 / 8]; // 160 bits = 20 bytes
        RandomNumberGenerator.Fill(bytes);
        return ToBase32String(bytes);
    }

    public string GetQrCodeUri(string username, string secret)
    {
        return $"otpauth://totp/IdentityFold:{Uri.EscapeDataString(username)}?secret={secret}&issuer=IdentityFold";
    }

    public string GenerateCode(string secret, DateTime timestamp)
    {
        var key = FromBase32String(secret);
        var counter = (long)(timestamp.Subtract(DateTime.UnixEpoch).TotalSeconds / TimeStep);
        var counterBytes = BitConverter.GetBytes(counter);
        if (BitConverter.IsLittleEndian) Array.Reverse(counterBytes);

        using var hmac = new HMACSHA1(key);
        var hash = hmac.ComputeHash(counterBytes);

        var offset = hash[^1] & 0x0F;
        var binary = ((hash[offset] & 0x7F) << 24)
                   | ((hash[offset + 1] & 0xFF) << 16)
                   | ((hash[offset + 2] & 0xFF) << 8)
                   | (hash[offset + 3] & 0xFF);

        var code = binary % (int)Math.Pow(10, CodeDigits);
        return code.ToString().PadLeft(CodeDigits, '0');
    }

    public bool ValidateCode(string secret, string code, DateTime timestamp)
    {
        if (string.IsNullOrEmpty(code) || code.Length != CodeDigits)
            return false;

        for (int i = -ValidationWindow; i <= ValidationWindow; i++)
        {
            var checkTime = timestamp.AddSeconds(i * TimeStep);
            if (GenerateCode(secret, checkTime) == code)
                return true;
        }
        return false;
    }

    private static string ToBase32String(byte[] data)
    {
        var sb = new StringBuilder();
        int bits = 0, value = 0;
        foreach (var b in data)
        {
            value = (value << 8) | b;
            bits += 8;
            while (bits >= 5)
            {
                sb.Append(Base32Chars[(value >> (bits - 5)) & 31]);
                bits -= 5;
            }
        }
        if (bits > 0)
            sb.Append(Base32Chars[(value << (5 - bits)) & 31]);
        return sb.ToString();
    }

    private static byte[] FromBase32String(string base32)
    {
        var result = new List<byte>();
        int bits = 0, value = 0;
        foreach (var c in base32.ToUpperInvariant())
        {
            var idx = Base32Chars.IndexOf(c);
            if (idx < 0) continue;
            value = (value << 5) | idx;
            bits += 5;
            if (bits >= 8)
            {
                result.Add((byte)((value >> (bits - 8)) & 255));
                bits -= 8;
            }
        }
        return result.ToArray();
    }
}
