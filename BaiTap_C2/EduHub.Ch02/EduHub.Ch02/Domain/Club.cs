namespace EduHub.Ch02.Domain;

/// <summary>
/// Đại diện cho một Câu lạc bộ sinh viên.
/// </summary>
public class Club
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public List<Member> Members { get; private set; }

    private Club(Guid id, string name, string description, DateTime createdAt)
    {
        Id = id;
        Name = name;
        Description = description;
        CreatedAt = createdAt;
        Members = new List<Member>();
    }

    /// <summary>
    /// Khởi tạo một Câu lạc bộ mới.
    /// </summary>
    public static Club Create(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Tên CLB không được để trống.", nameof(name));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Mô tả CLB không được để trống.", nameof(description));

        return new Club(Guid.NewGuid(), name.Trim(), description.Trim(), DateTime.Now);
    }

    /// <summary>
    /// Thêm một thành viên mới vào CLB (tránh trùng lặp).
    /// </summary>
    public void AddMember(Member member)
    {
        ArgumentNullException.ThrowIfNull(member);

        if (Members.Any(m => m.Id == member.Id || m.StudentCode == member.StudentCode))
            throw new InvalidOperationException($"Sinh viên {member.Name} ({member.StudentCode}) đã ở trong CLB.");

        Members.Add(member);
    }

    /// <summary>
    /// Trả về tổng số lượng thành viên hiện tại của CLB.
    /// </summary>
    public int MemberCount() => Members.Count;
}