using EduHub.Domain.Entities;

namespace EduHub.Domain.Interfaces;

public interface IClubRepository
{
    Task<(IReadOnlyList<Club> Items, int TotalCount)> SearchAsync(
        string? search,
        int skip,
        int take,
        CancellationToken ct = default);

    Task<Club?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken ct = default);
    void Add(Club club);
    void Remove(Club club);
}