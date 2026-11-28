# EduHub — Hệ thống Quản lý Câu lạc bộ & Sự kiện Sinh viên (Chương 1)

**Môn học:** IN4211 – Phát triển phần mềm hướng đối tượng  
**Trường:** Đại học Đồng Tháp  
**Sinh viên thực hiện:** Nguyễn Bùi Trọng Nghĩa (`0024419322`)  

---

## 1. Giới thiệu & Thiết kế Domain

**EduHub** là hệ thống hỗ trợ quản lý các Câu lạc bộ (CLB) và Sự kiện sinh viên tại Trường Đại học Đồng Tháp. Trong phạm vi Chương 1, dự án tập trung vào việc phân tích yêu cầu nghiệp vụ (User Stories), mô hình hóa miền nghiệp vụ (Domain Modeling) và cài đặt tầng lõi (Domain Layer) bằng ngôn ngữ C# (.NET 10) tuân thủ nghiêm ngặt các nguyên tắc lập trình hướng đối tượng.

### Kiến trúc các lớp Domain (`EduHub.Ch01.Domain`)

Hệ thống bao gồm 5 thực thể cốt lõi được thiết kế theo nguyên tắc **Đóng gói (Encapsulation)**, sử dụng **Factory Method (`Create`)** để kiểm tra tính hợp lệ của dữ liệu đầu vào và ngăn chặn việc khởi tạo hoặc thay đổi trạng thái trái phép từ bên ngoài:

* **`Member` (Thành viên):** Lưu trữ thông tin sinh viên (`Id`, `Name`, `Email`, `StudentCode`, `JoinedAt`). Cung cấp phương thức `IsActive()` để kiểm tra trạng thái hoạt động.
* **`Club` (Câu lạc bộ):** Quản lý thông tin CLB (`Id`, `Name`, `Description`, `CreatedAt`) và danh sách thành viên (`Members`). Cung cấp phương thức `AddMember(Member)` (có kiểm tra trùng lặp) và `MemberCount()`.
* **`Event` (Sự kiện):** Biểu diễn sự kiện do một CLB tổ chức (`Id`, `ClubId`, `Title`, `Date`, `Capacity`, `IsOnline`). Cung cấp phương thức `HasCapacity(int)` để kiểm tra sức chứa còn trống.
* **`Registration` (Phiếu đăng ký):** Bảng trung gian liên kết `Member` và `Event` (`Id`, `MemberId`, `EventId`, `RegisteredAt`, `Status`). Hỗ trợ quản lý vòng đời trạng thái (`Pending` $\rightarrow$ `Confirmed` / `Cancelled`) thông qua hai hành vi `Confirm()` và `Cancel()`, tự động ném ngoại lệ `InvalidOperationException` nếu vi phạm quy tắc chuyển trạng thái.
* **`CheckIn` (Ghi nhận điểm danh):** Lưu vết thời gian và hình thức điểm danh (`QR Code`, `Manual`) gắn với một phiếu đăng ký (`Id`, `RegistrationId`, `CheckedInAt`, `Method`). Cung cấp phương thức `Summary()` trả về chuỗi tóm tắt thông tin điểm danh.

### Tài liệu phân tích & thiết kế đi kèm
* Đặc tả yêu cầu người dùng: [`docs/user-stories.md`](docs/user-stories.md)
* Sơ đồ lớp sơ bộ (Class Diagram): [`docs/class-diagram.md`](docs/class-diagram.md)

---

## 2. Cấu trúc thư mục

```text
EduHub.Ch01/
├── Domain/
│   ├── Member.cs
│   ├── Club.cs
│   ├── Event.cs
│   ├── Registration.cs
│   └── CheckIn.cs
├── docs/
│   ├── user-stories.md
│   └── class-diagram.md
├── Program.cs
├── EduHub.Ch01.csproj
└── README.md
```

---

## 3. Hướng dẫn cài đặt và chạy ứng dụng

### Yêu cầu môi trường
* [.NET 10.0 SDK](https://dotnet.microsoft.com/download) trở lên.

### Các bước thực thi
1. Mở terminal và di chuyển vào thư mục chứa project `EduHub.Ch01`:
   ```bash
   cd BaiTap_C1_EduHub/EduHub.Ch01
   ```
2. Biên dịch (build) dự án để kiểm tra lỗi và cảnh báo:
   ```bash
   dotnet build
   ```
3. Chạy ứng dụng Console Demo:
   ```bash
   dotnet run
   ```

---

## 4. Kết quả chạy Demo

Chương trình `Program.cs` mô phỏng trọn vẹn luồng nghiệp vụ từ lúc khởi tạo CLB *"Tech Club"*, thêm 3 thành viên, tạo sự kiện *"Workshop AI"*, đăng ký & xác nhận tham dự, thực hiện check-in, xuất báo cáo tổng hợp cho đến kiểm thử ngoại lệ nghiệp vụ.

*(Lưu ý: Thay thế đường dẫn bên dưới bằng ảnh chụp màn hình console thực tế của bạn lưu trong thư mục `docs/`)*

![Kết quả chạy Console App EduHub](docs/demo-output.png)