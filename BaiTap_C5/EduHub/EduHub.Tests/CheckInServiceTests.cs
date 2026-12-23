using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using EduHub.Infrastructure.CheckIns;
using EduHub.Infrastructure.Identity;
using EduHub.Infrastructure.Persistence;
using EduHub.Infrastructure.Repositories;
using EduHub.Infrastructure.Security;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;

namespace EduHub.Tests;

public sealed class CheckInServiceTests : IDisposable
{
    private readonly SqliteConnection connection;
    private readonly EduHubDbContext db;
    private readonly CheckInService service;
    private readonly Event eventEntity;
    private readonly Guid memberId;
    private readonly string qrToken;

    public CheckInServiceTests()
    {
        connection = new SqliteConnection("Filename=:memory:");
        connection.Open();
        var options = new DbContextOptionsBuilder<EduHubDbContext>()
            .UseSqlite(connection)
            .Options;
        db = new EduHubDbContext(options);
        db.Database.EnsureCreated();

        memberId = Guid.NewGuid();
        db.Users.Add(new AppUser
        {
            Id = memberId,
            UserName = "checkin@example.test",
            Email = "checkin@example.test",
            DisplayName = "Check-in User"
        });
        var club = Club.Create("Test Club", "Check-in tests");
        eventEntity = Event.Create("Test Event", club.Id, DateTime.UtcNow.AddDays(1));
        db.Clubs.Add(club);
        db.Events.Add(eventEntity);
        db.Registrations.Add(Registration.Create(memberId, eventEntity.Id));
        db.SaveChanges();

        var key = Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32));
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Qr:Key"] = key })
            .Build();
        var qr = new QrTokenService(configuration);
        qrToken = qr.Create(eventEntity.Id);
        service = new CheckInService(
            new EfEventRepository(db),
            new Mock<IRegistrationRepository>().Object,
            new EfCheckInRepository(db),
            qr,
            db);
    }

    [Fact]
    public async Task CheckIn_ValidRegistration_CreatesCheckIn()
    {
        var result = await service.CheckInAsync(eventEntity.Id, memberId, qrToken);

        Assert.Equal(eventEntity.Id, (await db.Registrations.SingleAsync()).EventId);
        Assert.Equal((await db.Registrations.SingleAsync()).Id, result.RegistrationId);
        Assert.Single(await db.CheckIns.ToListAsync());
    }

    [Fact]
    public async Task CheckIn_Twice_ThrowsConflict()
    {
        await service.CheckInAsync(eventEntity.Id, memberId, qrToken);

        await Assert.ThrowsAsync<EduHub.Application.Common.Exceptions.ConflictException>(
            () => service.CheckInAsync(eventEntity.Id, memberId, qrToken));
    }

    [Fact]
    public async Task CheckIn_InvalidQr_ThrowsForbidden()
    {
        await Assert.ThrowsAsync<EduHub.Application.Common.Exceptions.ForbiddenException>(
            () => service.CheckInAsync(eventEntity.Id, memberId, "invalid.qr"));
    }

    public void Dispose()
    {
        db.Dispose();
        connection.Dispose();
    }
}
