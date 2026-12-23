using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Infrastructure.Repositories;

public class InMemoryClubRepository : IClubRepository
{
    private static readonly List<Club> _clubs = new();
    private static readonly object _lock = new();

    public Task<IEnumerable<Club>> GetAllAsync(CancellationToken ct = default)
    {
        lock (_lock)
        {
            return Task.FromResult<IEnumerable<Club>>(_clubs.ToList());
        }
    }

    public Task<Club?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        lock (_lock)
        {
            var club = _clubs.FirstOrDefault(c => c.Id == id);
            return Task.FromResult(club);
        }
    }

    public Task AddAsync(Club club, CancellationToken ct = default)
    {
        lock (_lock)
        {
            _clubs.Add(club);
            return Task.CompletedTask;
        }
    }

    public Task UpdateAsync(Club club, CancellationToken ct = default)
    {
        lock (_lock)
        {
            var index = _clubs.FindIndex(c => c.Id == club.Id);
            if (index != -1)
            {
                _clubs[index] = club;
            }
            return Task.CompletedTask;
        }
    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        lock (_lock)
        {
            var club = _clubs.FirstOrDefault(c => c.Id == id);
            if (club is null)
                throw new KeyNotFoundException($"Không tìm thấy câu lạc bộ với Id: {id}");

            _clubs.Remove(club);
            return Task.CompletedTask;
        }
    }
}