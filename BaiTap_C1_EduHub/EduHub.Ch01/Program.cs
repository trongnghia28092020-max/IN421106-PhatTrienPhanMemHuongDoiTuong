using System.Text;
using EduHub.Ch01.Domain;

Console.OutputEncoding = Encoding.UTF8;
const string Separator = "============================================================";

void PrintHeader(string title)
{
    Console.WriteLine();
    Console.WriteLine(Separator);
    Console.WriteLine($" {title}");
    Console.WriteLine(Separator);
}

// BƯỚC 1: Tạo CLB "Tech Club"
PrintHeader("BƯỚC 1: KHỞI TẠO CÂU LẠC BỘ");
var techClub = Club.Create("Tech Club", "CLB Công nghệ thông tin và Lập trình - Đại học Đồng Tháp");
Console.WriteLine($"Đã tạo CLB: {techClub.Name} (ID: {techClub.Id})");
Console.WriteLine($"Mô tả: {techClub.Description}");

// BƯỚC 2: Thêm 3 thành viên vào CLB
PrintHeader("BƯỚC 2: THÊM THÀNH VIÊN VÀO CLB");
var member1 = Member.Create("Nguyễn Văn An", "an.nv@student.dthu.edu.vn", "0022410001");
var member2 = Member.Create("Trần Thị Bình", "binh.tt@student.dthu.edu.vn", "0022410002");
var member3 = Member.Create("Lê Hoàng Cường", "cuong.lh@student.dthu.edu.vn", "0022410003");

techClub.AddMember(member1);
techClub.AddMember(member2);
techClub.AddMember(member3);

Console.WriteLine($"Đã thêm thành công {techClub.MemberCount()} thành viên vào {techClub.Name}:");
foreach (var m in techClub.Members)
{
    Console.WriteLine($" - {m.Name} | MSSV: {m.StudentCode} | Email: {m.Email}");
}

// BƯỚC 3: Tạo 1 sự kiện cho CLB
PrintHeader("BƯỚC 3: TẠO SỰ KIỆN MỚI");
var aiWorkshop = Event.Create(
    clubId: techClub.Id,
    title: "Workshop AI & Ứng dụng trong Phát triển Phần mềm",
    date: DateTime.Now.AddDays(7),
    capacity: 50,
    isOnline: false
);
Console.WriteLine($"Sự kiện: {aiWorkshop.Title}");
Console.WriteLine($"Thời gian: {aiWorkshop.Date:dd/MM/yyyy HH:mm} | Sức chứa: {aiWorkshop.Capacity} | Hình thức: {(aiWorkshop.IsOnline ? "Online" : "Offline")}");

// BƯỚC 4: 2 thành viên đăng ký tham dự sự kiện -> Confirm()
PrintHeader("BƯỚC 4: ĐĂNG KÝ SỰ KIỆN & XÁC NHẬN");
var registrations = new List<Registration>();

if (aiWorkshop.HasCapacity(registrations.Count))
{
    var reg1 = Registration.Create(member1.Id, aiWorkshop.Id);
    Console.WriteLine($"[Tạo phiếu] {member1.Name} đăng ký -> Trạng thái ban đầu: {reg1.Status}");
    reg1.Confirm();
    Console.WriteLine($"[Xác nhận]  {member1.Name} -> Trạng thái hiện tại: {reg1.Status}");
    registrations.Add(reg1);
}

if (aiWorkshop.HasCapacity(registrations.Count))
{
    var reg2 = Registration.Create(member2.Id, aiWorkshop.Id);
    Console.WriteLine($"[Tạo phiếu] {member2.Name} đăng ký -> Trạng thái ban đầu: {reg2.Status}");
    reg2.Confirm();
    Console.WriteLine($"[Xác nhận]  {member2.Name} -> Trạng thái hiện tại: {reg2.Status}");
    registrations.Add(reg2);
}

// BƯỚC 5: 1 thành viên thực hiện check-in
PrintHeader("BƯỚC 5: ĐIỂM DANH (CHECK-IN) SỰ KIỆN");
var checkIns = new List<CheckIn>();
var firstReg = registrations[0]; // Phiếu của member1

if (firstReg.Status == RegistrationStatus.Confirmed)
{
    var checkIn1 = CheckIn.Create(firstReg.Id, CheckInMethod.QrCode);
    checkIns.Add(checkIn1);
    Console.WriteLine($"Thành viên {member1.Name} check-in thành công!");
    Console.WriteLine(checkIn1.Summary());
}

// BƯỚC 6: In báo cáo tham dự
PrintHeader("BƯỚC 6: BÁO CÁO THAM DỰ SỰ KIỆN");
Console.WriteLine($"Tên sự kiện      : {aiWorkshop.Title}");
Console.WriteLine($"Tổng số đăng ký  : {registrations.Count}/{aiWorkshop.Capacity}");
Console.WriteLine($"Tổng số check-in : {checkIns.Count}");
Console.WriteLine("Danh sách chi tiết:");

foreach (var reg in registrations)
{
    var member = techClub.Members.First(m => m.Id == reg.MemberId);
    var isCheckedIn = checkIns.Any(c => c.RegistrationId == reg.Id);
    Console.WriteLine($" - {member.Name} ({member.StudentCode}) | Trạng thái: {reg.Status} | Check-in: {(isCheckedIn ? "Đã có mặt" : "Chưa check-in")}");
}

// BƯỚC 7 (Mở rộng): Kiểm thử vi phạm luật nghiệp vụ (Business Rule Validation)
PrintHeader("BƯỚC 7: KIỂM THỬ NGOẠI LỆ NGHIỆP VỤ");
try
{
    Console.WriteLine("Thử tạo phiếu đăng ký cho thành viên thứ 3, sau đó Huỷ (Cancel) và cố tình Xác nhận lại (Confirm)...");
    var reg3 = Registration.Create(member3.Id, aiWorkshop.Id);
    reg3.Cancel();
    Console.WriteLine($"Trạng thái sau khi huỷ: {reg3.Status}");

    // Dòng này sẽ ném ra InvalidOperationException
    reg3.Confirm();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"[Bắt lỗi thành công - InvalidOperationException]: {ex.Message}");
}

Console.WriteLine();
Console.WriteLine("Hoàn tất chương trình demo EduHub Ch01!");