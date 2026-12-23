namespace EduHub.Ch02.Domain;

/// <summary>
/// Các hình thức điểm danh tại sự kiện.
/// </summary>
public static class CheckInMethod
{
    public const string QrCode = "QR Code";
    public const string Manual = "Manual";
}

/// <summary>
/// Ghi nhận thông tin điểm danh của thành viên tại sự kiện.
/// </summary>
public class CheckIn
{
    public Guid Id { get; private set; }
    public Guid RegistrationId { get; private set; }
    public DateTime CheckedInAt { get; private set; }
    public string Method { get; private set; }

    private CheckIn(Guid id, Guid registrationId, DateTime checkedInAt, string method)
    {
        Id = id;
        RegistrationId = registrationId;
        CheckedInAt = checkedInAt;
        Method = method;
    }

    /// <summary>
    /// Khởi tạo bản ghi điểm danh mới.
    /// </summary>
    public static CheckIn Create(Guid registrationId, string method)
    {
        if (registrationId == Guid.Empty)
            throw new ArgumentException("RegistrationId không hợp lệ.", nameof(registrationId));

        if (string.IsNullOrWhiteSpace(method))
            throw new ArgumentException("Phương thức check-in không được để trống.", nameof(method));

        return new CheckIn(Guid.NewGuid(), registrationId, DateTime.Now, method.Trim());
    }

    /// <summary>
    /// Trả về chuỗi tóm tắt thông tin điểm danh.
    /// </summary>
    public string Summary()
    {
        return $"[Check-In] ID: {Id.ToString()[..8]} | RegID: {RegistrationId.ToString()[..8]} | Lúc: {CheckedInAt:HH:mm:ss dd/MM/yyyy} | Hình thức: {Method}";
    }
}