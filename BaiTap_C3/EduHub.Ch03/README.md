# EduHub - Chương 3: Clean Architecture & REST API cơ bản (.NET 10)

Bộ khung ứng dụng quản lý câu lạc bộ sinh viên (**EduHub Skeleton**) theo kiến trúc **Clean Architecture 4 lớp**, RESTful API, Swagger UI và Unit Test với xUnit + Moq.

## 1. Thông tin sinh viên
- **Họ và tên:** Nguyễn Bùi Trọng Nghĩa
- **MSSV:** 0024419322
- **Học phần:** IN4211 - Phát triển phần mềm hướng đối tượng

## 2. Cấu trúc giải pháp (5 Projects)
- **`EduHub.Domain`**: Chứa Entity (`Club`), luật nghiệp vụ cốt lõi và Interface (`IClubRepository`), không phụ thuộc lớp ngoài.
- **`EduHub.Application`**: Xử lý các Use Case thông qua Command/Query Handlers (`CreateClubCommandHandler`, `GetClubsQueryHandler`, `GetClubByIdQueryHandler`, `DeleteClubCommandHandler`).
- **`EduHub.Infrastructure`**: Cài đặt `InMemoryClubRepository` lưu dữ liệu tạm trong bộ nhớ có đồng bộ luồng.
- **`EduHub.API`**: Lớp Presentation (`ClubsController`), đăng ký Dependency Injection và cấu hình Swagger.
- **`EduHub.Tests`**: Unit test lớp Application bằng xUnit và Moq.

## 3. Các endpoint của `/api/clubs`
| Method | Route | Mô tả | Status Code |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/clubs` | Lấy danh sách câu lạc bộ | `200 OK` |
| `GET` | `/api/clubs/{id}` | Lấy câu lạc bộ theo `Guid` | `200 OK`, `404 Not Found` |
| `POST` | `/api/clubs` | Tạo mới câu lạc bộ | `201 Created`, `400 Bad Request` |
| `DELETE` | `/api/clubs/{id}` | Xóa câu lạc bộ theo `Guid` | `204 No Content`, `404 Not Found` |

## 4. Cách build, chạy test và chạy API
```bash
dotnet build
dotnet test
dotnet run --project EduHub.API