using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace EduHub.Infrastructure.Security;

public sealed class QrTokenService(IConfiguration configuration)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private const int LifetimeMinutes = 15;

    public string Create(Guid eventId, DateTime? nowUtc = null)
    {
        if (eventId == Guid.Empty)
            throw new ArgumentException("EventId không hợp lệ.", nameof(eventId));

        var now = nowUtc?.ToUniversalTime() ?? DateTime.UtcNow;
        var payload = new QrPayload(eventId, now.AddMinutes(LifetimeMinutes));
        var body = Encode(JsonSerializer.SerializeToUtf8Bytes(payload, JsonOptions));
        var signature = Encode(Sign(Encoding.UTF8.GetBytes(body)));
        return $"{body}.{signature}";
    }

    public QrPayload? Validate(string? token, DateTime? nowUtc = null)
    {
        if (string.IsNullOrWhiteSpace(token))
            return null;

        try
        {
            var parts = token.Split('.', StringSplitOptions.None);
            if (parts.Length != 2 || parts[0].Length == 0 || parts[1].Length == 0)
                return null;

            var body = parts[0];
            var providedSignature = Decode(parts[1]);
            var expectedSignature = Sign(Encoding.UTF8.GetBytes(body));

            if (!CryptographicOperations.FixedTimeEquals(providedSignature, expectedSignature))
                return null;

            var payload = JsonSerializer.Deserialize<QrPayload>(Decode(body), JsonOptions);
            if (payload is null || payload.EventId == Guid.Empty)
                return null;

            var now = nowUtc?.ToUniversalTime() ?? DateTime.UtcNow;
            return payload.ExpiresAtUtc > now ? payload : null;
        }
        catch (FormatException)
        {
            return null;
        }
        catch (JsonException)
        {
            return null;
        }
        catch (ArgumentException)
        {
            return null;
        }
    }

    private byte[] Sign(byte[] data)
        => HMACSHA256.HashData(GetKey(), data);

    private byte[] GetKey()
    {
        var key = configuration["Qr:Key"];
        if (string.IsNullOrWhiteSpace(key) || Encoding.UTF8.GetByteCount(key) < 32)
            throw new InvalidOperationException("Qr:Key phải được cung cấp qua secret configuration và dài tối thiểu 32 bytes.");
        return Encoding.UTF8.GetBytes(key);
    }

    private static string Encode(byte[] value)
        => Convert.ToBase64String(value).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    private static byte[] Decode(string value)
    {
        var normalized = value.Replace('-', '+').Replace('_', '/');
        normalized = normalized.PadRight(normalized.Length + (4 - normalized.Length % 4) % 4, '=');
        return Convert.FromBase64String(normalized);
    }
}

public sealed record QrPayload(Guid EventId, DateTime ExpiresAtUtc);
