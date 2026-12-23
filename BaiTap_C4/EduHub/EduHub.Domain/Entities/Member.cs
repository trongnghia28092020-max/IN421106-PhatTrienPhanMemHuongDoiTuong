namespace EduHub.Domain.Entities;

public class Member
{
    public Guid Id { get; private set; }
    public string StudentId { get; private set; } = string.Empty;
    public string FullName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    private Member() { }

    public static Member Create(string studentId, string fullName, string email)
    {
        if (string.IsNullOrWhiteSpace(studentId))
            throw new ArgumentException("Mã sinh viên không được để trống.", nameof(studentId));
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Họ tên không được để trống.", nameof(fullName));
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email không được để trống.", nameof(email));

        return new Member
        {
            Id = Guid.NewGuid(),
            StudentId = studentId.Trim(),
            FullName = fullName.Trim(),
            Email = email.Trim().ToLowerInvariant(),
            CreatedAt = DateTime.UtcNow
        };
    }
}