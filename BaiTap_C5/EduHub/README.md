# EduHub – Chương 5 Security

## Cấu hình secret bằng User Secrets

Không đặt JWT key, QR key hoặc password PostgreSQL trong `appsettings*.json`.
Chạy PowerShell từ thư mục `BaiTap_C5/EduHub`:

```powershell
dotnet user-secrets init --project .\EduHub.API\EduHub.API.csproj

$jwtKey = [Convert]::ToHexString([System.Security.Cryptography.RandomNumberGenerator]::GetBytes(32))
$qrKey = [Convert]::ToHexString([System.Security.Cryptography.RandomNumberGenerator]::GetBytes(32))

dotnet user-secrets set "Jwt:Key" $jwtKey --project .\EduHub.API\EduHub.API.csproj
dotnet user-secrets set "Qr:Key" $qrKey --project .\EduHub.API\EduHub.API.csproj
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=eduhub;Username=postgres;Password=<mat-khau-local>" --project .\EduHub.API\EduHub.API.csproj
```

`Jwt:Key` và `Qr:Key` phải có tối thiểu 32 bytes. Không commit file secrets vào Git.

## Migration và khởi chạy

Cài EF CLI nếu máy chưa có:

```powershell
dotnet tool install --global dotnet-ef --version 10.*
```

Thực hiện theo thứ tự:

```powershell
cd .\BaiTap_C5\EduHub

dotnet ef migrations add Ch05SecurityCheckIn `
  --project .\EduHub.Infrastructure\EduHub.Infrastructure.csproj `
  --startup-project .\EduHub.API\EduHub.API.csproj `
  --output-dir Migrations

dotnet ef database update `
  --project .\EduHub.Infrastructure\EduHub.Infrastructure.csproj `
  --startup-project .\EduHub.API\EduHub.API.csproj

dotnet run --project .\EduHub.API\EduHub.API.csproj
```

Nếu migration đã được tạo ở nhánh hiện tại, chỉ chạy `dotnet ef database update`. Ở Development, `Database:AutoMigrate` mặc định bật; vẫn nên tạo migration và kiểm tra migration history trước khi chạy môi trường dùng chung.

## Tài khoản mẫu

Tài khoản không được seed với password cố định. Tạo một tài khoản Member qua API:

```http
POST /api/auth/register
Content-Type: application/json

{
  "email": "member@example.test",
  "password": "<mat-khau-local-tu-12-ky-tu>",
  "displayName": "Test Member"
}
```

Tài khoản đăng ký mới được gán role `Member`. Các role `Admin` và `Member` được tạo khi startup/seed. Chỉ cấp `Admin` cho tài khoản quản trị bằng quy trình quản trị riêng; không đưa password hoặc secret quản trị vào source code.

Sau khi đăng nhập, dùng `accessToken` trong header:

```text
Authorization: Bearer <accessToken>
```

Admin có thể tạo QR bằng `POST /api/events/{eventId}/qr`. Member check-in bằng `POST /api/events/{eventId}/check-in` với body:

```json
{
  "qrToken": "<qrToken>"
}
```

## Chạy test

Từ thư mục `BaiTap_C5/EduHub`:

```powershell
dotnet test .\EduHub.Tests\EduHub.Tests.csproj
```

Các nhóm test gồm Argon2 password hashing, refresh-token rotation/reuse detection, authorization 401/403, QR token và check-in SQLite.

## Lỗi build/reference thường gặp

- `CS0234` hoặc `CS0246` với `Microsoft.AspNetCore.Authorization` trong test: giữ `FrameworkReference Include="Microsoft.AspNetCore.App"` và `PackageReference Include="Microsoft.AspNetCore.Authorization"` trong `EduHub.Tests.csproj`, sau đó chạy `dotnet restore`.
- `Jwt:Key ... tối thiểu 32 bytes`: chạy lại lệnh `dotnet user-secrets set "Jwt:Key" ...`.
- `Qr:Key ... tối thiểu 32 bytes`: chạy lại lệnh `dotnet user-secrets set "Qr:Key" ...`.
- Không kết nối được PostgreSQL: kiểm tra `ConnectionStrings:DefaultConnection` trong User Secrets, sau đó chạy lại `dotnet ef database update`.
- `dotnet ef` không tìm thấy: cài `dotnet-ef` phiên bản 10.* rồi mở lại terminal.
