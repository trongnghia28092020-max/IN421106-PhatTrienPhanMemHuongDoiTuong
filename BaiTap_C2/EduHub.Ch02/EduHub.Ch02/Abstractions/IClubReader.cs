namespace EduHub.Ch02.Abstractions;

using EduHub.Ch02.Domain;

/// <summary>
/// Hợp đồng chỉ đọc dữ liệu câu lạc bộ (tuân thủ ISP/LSP).
/// </summary>
public interface IClubReader
{
    IReadOnlyList<Club> GetAll();
    Club? GetById(Guid id);
}