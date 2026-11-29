# EduHub – Refactoring với SOLID, Design Patterns & xUnit (Chương 2)

**Môn học:** IN4211 – Phát triển phần mềm hướng đối tượng  
**Trường:** Đại học Đồng Tháp  
**Sinh viên thực hiện:** Nguyễn Bùi Trọng Nghĩa (`0024419322`)

---

## 1. Phân tích vi phạm SOLID trong `ClubManager` (Nhiệm vụ 1)

| Nguyên lý | Vi phạm trong `ClubManager` (Starter) | Hậu quả | Giải pháp Refactor |
| :--- | :--- | :--- | :--- |
| **S – Single Responsibility** | Hàm `CreateClub` vừa validate dữ liệu, vừa lưu danh sách, vừa ghi log file, vừa gửi thông báo. | Một class có quá nhiều lý do để thay đổi, khó đọc và khó bảo trì. | Tách thành `ClubService`, `EventService`, `ReportService`, `IAppLogger`, `INotificationService`. |
| **O – Open/Closed** | Dùng chuỗi `if / else` kiểm tra đuôi email hoặc nhánh kênh gửi tin trực tiếp trong hàm nghiệp vụ. | Mỗi lần thêm kênh thông báo mới (SMS, Slack) phải sửa code cũ, dễ phát sinh lỗi. | Dùng abstraction `INotificationService`; thêm kênh mới chỉ cần tạo class mới cài đặt interface này. |
| **L – Liskov Substitution & I – Interface Segregation** | Interface/Repository gom chung mọi thao tác đọc, ghi, lập sự kiện, điểm danh, xuất báo cáo. | Các thành phần chỉ cần một phần chức năng (như kho chỉ đọc, kiosk điểm danh) bị ép cài hàm thừa hoặc ném `NotSupportedException`. | Tách nhỏ thành `IClubReader`, `IClubRepository`, `IEventPlanner`, `IEventCheckIn`. |
| **D – Dependency Inversion** | Tự `new` class cụ thể bên trong service và gọi trực tiếp `File.AppendAllText`, `Console.WriteLine`. | Code nghiệp vụ dính chặt vào hạ tầng lưu trữ/console, không thể thay thế bằng bản giả khi viết unit test. | Tiêm phụ thuộc qua constructor (DI); tập trung khởi tạo object cụ thể tại `Program.cs` (Composition Root). |

---

## 2. Kiến trúc Refactor & Design Patterns áp dụng (Nhiệm vụ 2 & 3)

### Cấu trúc thư mục
```text
EduHub.Ch02/
├── Domain/          # Các thực thể nghiệp vụ thuần (Member, Club, Event, Registration, CheckIn, ClubStat)
├── Abstractions/    # Các interface hợp đồng (IClubRepository, IAppLogger, INotificationService, ...)
├── Infrastructure/  # Cài đặt cụ thể và các Design Pattern
├── Services/        # Điều phối nghiệp vụ (ClubService, EventService, ReportService)
└── Program.cs       # Composition Root lắp ráp dependency và chạy demo

EduHub.Ch02.Tests/
└── Domain/          # Unit test xUnit theo mô hình Arrange-Act-Assert (ClubTests, EventTests)