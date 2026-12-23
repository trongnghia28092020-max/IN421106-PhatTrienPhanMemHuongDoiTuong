using System.Text;
using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;
using EduHub.Ch02.Infrastructure;
using EduHub.Ch02.Services;

Console.OutputEncoding = Encoding.UTF8;
const string Separator = "============================================================";

void Section(string title)
{
    Console.WriteLine();
    Console.WriteLine(Separator);
    Console.WriteLine($" {title}");
    Console.WriteLine(Separator);
}

// Composition Root: khởi tạo dependency và ráp nối
IAppLogger logger = new ConsoleLogger();
INotificationServiceFactory notifierFactory = new NotificationServiceFactory();
INotificationService defaultNotifier = notifierFactory.Create(NotificationChannel.Email);

IClubRepository clubRepo = new LoggingClubRepository(new InMemoryClubRepository(), logger);
var clubService = new ClubService(clubRepo, defaultNotifier, logger);
var eventService = new EventService(clubRepo, logger);
var reportService = new ReportService();

// Đăng ký Observer cho sự kiện mới
eventService.Subscribe(new LogNotifier(logger));
eventService.Subscribe(new EmailNotifier(defaultNotifier));

Section("1. TẠO CLB & THÊM THÀNH VIÊN");
var club = clubService.CreateClub("Tech Club", "CLB Công nghệ thông tin ĐHĐT", "techclub@dthu.edu.vn");
var m1 = Member.Create("Nguyễn Văn An", "a@student.dthu.edu.vn", "0024410001");
var m2 = Member.Create("Trần Thị Bình", "b@student.dthu.edu.vn", "0024410002");
clubService.AddMemberToClub(club.Id, m1);
clubService.AddMemberToClub(club.Id, m2);

Section("2. OBSERVER: TẠO SỰ KIỆN -> CÁC OBSERVER ĐƯỢC BÁO");
var ev = eventService.CreateEvent(club.Id, "Workshop SOLID", DateTime.Now.AddDays(5), 50, false);

var reg1 = eventService.Register(ev.Id, m1.Id);
reg1.Confirm();
var reg2 = eventService.Register(ev.Id, m2.Id);
reg2.Confirm();
eventService.CheckInMember(reg1.Id, CheckInMethod.QrCode);

Section("3. STRATEGY: XUẤT BÁO CÁO (CONSOLE & CSV)");
var stats = eventService.BuildStats();
Console.WriteLine(reportService.Generate(new ConsoleReportStrategy(), stats));
Console.WriteLine("--- CSV ---");
Console.WriteLine(reportService.Generate(new CsvReportStrategy(), stats));

Section("4. FACTORY: THỬ CÁC KÊNH THÔNG BÁO");
foreach (var channel in Enum.GetValues<NotificationChannel>())
{
    notifierFactory.Create(channel).Send("a@student.dthu.edu.vn", $"Thử kênh {channel}");
}

Section("5. KIỂM TRA DỮ LIỆU SAI / LUẬT NGHIỆP VỤ");
try
{
    var invalidClub = Club.Create("", "Mô tả");
    Console.WriteLine(invalidClub.Name);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"[Bắt lỗi hợp lệ]: {ex.Message}");
}