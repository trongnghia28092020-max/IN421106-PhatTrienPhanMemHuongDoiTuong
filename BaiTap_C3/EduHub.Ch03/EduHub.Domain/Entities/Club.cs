namespace EduHub.Domain.Entities;

public class Club
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    private Club() { }

    public static Club Create(string name, string description)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name, nameof(name));
        if (name.Trim().Length > 50)
            throw new ArgumentException("Tên câu lạc bộ không được vượt quá 50 ký tự.", nameof(name));

        return new Club
        {
            Name = name.Trim(),
            Description = description?.Trim() ?? string.Empty
        };
    }
}