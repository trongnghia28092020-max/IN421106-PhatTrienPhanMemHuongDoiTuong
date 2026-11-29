using System;
using System.Collections.Generic;
using System.Text;
using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Infrastructure;
/// <summary>
/// Kho lưu trữ câu lạc bộ trong bộ nhớ.
/// </summary>
public class InMemoryClubRepository : IClubRepository
{
    private readonly List<Club> _clubs = new();

    public void Add(Club club)
    {
        ArgumentNullException.ThrowIfNull(club);
        _clubs.Add(club);
    }

    public IReadOnlyList<Club> GetAll() => _clubs.AsReadOnly();

    public Club? GetById(Guid id) => _clubs.FirstOrDefault(c => c.Id == id);
}
