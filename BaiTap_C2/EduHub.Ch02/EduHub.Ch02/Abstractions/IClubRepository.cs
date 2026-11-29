namespace EduHub.Ch02.Abstractions;

using EduHub.Ch02.Domain;

/// <summary>
/// Hợp đồng đọc/ghi kho lưu trữ câu lạc bộ.
/// </summary>
public interface IClubRepository : IClubReader
{
    void Add(Club club);
}