namespace EduHub.Ch02.Domain;

/// <summary>
/// Các hằng số trạng thái của phiếu đăng ký sự kiện.
/// </summary>
public static class RegistrationStatus
{
    public const string Pending = "Pending";
    public const string Confirmed = "Confirmed";
    public const string Cancelled = "Cancelled";
}

/// <summary>
/// Phiếu đăng ký tham dự sự kiện của thành viên.
/// </summary>
public class Registration
{
    public Guid Id { get; private set; }
    public Guid MemberId { get; private set; }
    public Guid EventId { get; private set; }
    public DateTime RegisteredAt { get; private set; }
    public string Status { get; private set; }

    private Registration(Guid id, Guid memberId, Guid eventId, DateTime registeredAt, string status)
    {
        Id = id;
        MemberId = memberId;
        EventId = eventId;
        RegisteredAt = registeredAt;
        Status = status;
    }

    /// <summary>
    /// Tạo phiếu đăng ký mới với trạng thái ban đầu là Pending.
    /// </summary>
    public static Registration Create(Guid memberId, Guid eventId)
    {
        if (memberId == Guid.Empty)
            throw new ArgumentException("MemberId không hợp lệ.", nameof(memberId));

        if (eventId == Guid.Empty)
            throw new ArgumentException("EventId không hợp lệ.", nameof(eventId));

        return new Registration(Guid.NewGuid(), memberId, eventId, DateTime.Now, RegistrationStatus.Pending);
    }

    /// <summary>
    /// Xác nhận phiếu đăng ký tham gia sự kiện.
    /// </summary>
    public void Confirm()
    {
        if (Status == RegistrationStatus.Cancelled)
            throw new InvalidOperationException("Không thể xác nhận phiếu đăng ký đã bị huỷ.");

        if (Status == RegistrationStatus.Confirmed)
            throw new InvalidOperationException("Phiếu đăng ký này đã được xác nhận trước đó.");

        Status = RegistrationStatus.Confirmed;
    }

    /// <summary>
    /// Huỷ phiếu đăng ký tham gia sự kiện.
    /// </summary>
    public void Cancel()
    {
        if (Status == RegistrationStatus.Cancelled)
            throw new InvalidOperationException("Phiếu đăng ký đã ở trạng thái huỷ.");

        Status = RegistrationStatus.Cancelled;
    }
}