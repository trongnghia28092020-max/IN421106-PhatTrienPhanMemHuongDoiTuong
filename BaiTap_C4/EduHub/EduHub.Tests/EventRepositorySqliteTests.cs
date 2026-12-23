using EduHub.Domain.Entities;
using EduHub.Infrastructure.Persistence;
using EduHub.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Tests;

public class EventRepositorySqliteTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly EduHubDbContext _db;

    public EventRepositorySqliteTests()
    {
        _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<EduHubDbContext>()
            .UseSqlite(_connection)
            .Options;

        _db = new EduHubDbContext(options);
        _db.Database.EnsureCreated();
    }

    [Fact]
    public async Task SearchAsync_FilterByKeyword_ReturnsMatchingEvents()
    {
        // Arrange
        var club = Club.Create("CLB Lập Trình", "Nghiên cứu công nghệ");
        _db.Clubs.Add(club);

        var ev1 = Event.Create(
            name: "Workshop .NET 10",
            clubId: club.Id,
            startTime: DateTime.UtcNow.AddDays(2),
            capacity: 50,
            description: "Workshop chuyên đề .NET 10",
            location: "B1");

        var ev2 = Event.Create(
            name: "Giao lưu bóng đá",
            clubId: club.Id,
            startTime: DateTime.UtcNow.AddDays(4),
            capacity: 30,
            description: "Giao lưu thể thao",
            location: "Sân vận động");

        _db.Events.AddRange(ev1, ev2);
        await _db.SaveChangesAsync();

        var repo = new EfEventRepository(_db);

        // Act
        var (items, totalCount) = await repo.SearchAsync(
            clubId: null,
            search: ".NET",
            skip: 0,
            take: 10);

        // Assert
        Assert.Equal(1, totalCount);
        Assert.Single(items);
        Assert.Equal("Workshop .NET 10", items[0].Name);
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }
}