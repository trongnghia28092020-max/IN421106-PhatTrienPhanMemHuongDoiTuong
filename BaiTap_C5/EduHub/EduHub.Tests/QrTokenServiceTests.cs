using System.Security.Cryptography;
using Microsoft.Extensions.Configuration;
using EduHub.Infrastructure.Security;

namespace EduHub.Tests;

public sealed class QrTokenServiceTests
{
    [Fact]
    public void CreateAndValidate_ReturnsPayloadForValidToken()
    {
        var service = CreateService();
        var eventId = Guid.NewGuid();
        var now = DateTime.UtcNow;

        var token = service.Create(eventId, now);
        var payload = service.Validate(token, now.AddMinutes(1));

        Assert.NotNull(payload);
        Assert.Equal(eventId, payload.EventId);
        Assert.Equal(now.AddMinutes(15), payload.ExpiresAtUtc);
    }

    [Fact]
    public void Validate_RejectsTamperedSignatureBeforePayloadParsing()
    {
        var service = CreateService();
        var token = service.Create(Guid.NewGuid());
        var parts = token.Split('.');
        var tampered = $"{parts[0]}.invalid-signature";

        Assert.Null(service.Validate(tampered));
    }

    [Fact]
    public void Validate_RejectsExpiredAndMalformedTokens()
    {
        var service = CreateService();
        var now = DateTime.UtcNow;
        var expired = service.Create(Guid.NewGuid(), now.AddMinutes(-16));

        Assert.Null(service.Validate(expired, now));
        Assert.Null(service.Validate("not-a-token", now));
        Assert.Null(service.Validate("eyJub3QiOiJxcn0.invalid", now));
    }

    private static QrTokenService CreateService()
    {
        var key = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Qr:Key"] = key
            })
            .Build();
        return new QrTokenService(configuration);
    }
}
