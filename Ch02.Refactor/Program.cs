using System.Text;
using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;
using EduHub.Ch02.Notifications;
using EduHub.Ch02.Patterns.Observers;
using EduHub.Ch02.Patterns.Strategies;
using EduHub.Ch02.Repositories;
using EduHub.Ch02.Services;

Console.OutputEncoding = Encoding.UTF8;

static void Header(string title) => Console.WriteLine($"\n--- {title} ---");

IAppLogger logger = new ConsoleLogger();
IClubRepository baseClubRepo = new InMemoryClubRepository();
IClubRepository clubRepo = new LoggingClubRepository(baseClubRepo, logger);
IMemberRepository memberRepo = new InMemoryMemberRepository();
IEventRepository eventRepo = new InMemoryEventRepository();
INotificationServiceFactory notificationFactory = new NotificationServiceFactory();

IClubService clubService = new ClubService(clubRepo, memberRepo, logger, notificationFactory);
IEventService eventService = new EventService(clubRepo, memberRepo, eventRepo, logger);
IReportService reportService = new ReportService(clubRepo, memberRepo, eventRepo);

eventService.Subscribe(new LogNotifier(logger));
eventService.Subscribe(new EmailNotifier(notificationFactory.Create(NotificationChannel.Email)));

Header("1. Tạo CLB & thêm thành viên (SRP + Decorator + Factory)");
var techClub = clubService.CreateClub("Tech Club", "CLB Công nghệ thông tin", "president@dthu.edu.vn");
var member1 = clubService.AddMember(techClub.Id, "Nguyễn Văn An", "an.nv@student.dthu.edu.vn");
var member2 = clubService.AddMember(techClub.Id, "Trần Thị Bình", "binh.tt@student.dthu.edu.vn");

Header("2. Tạo sự kiện (Observer)");
var workshop = eventService.CreateEvent(techClub.Id, "Workshop SOLID & Patterns", new DateTime(2026, 12, 5, 14, 0, 0));

Header("3. Đăng ký & Check-in (Domain rules)");
Console.WriteLine($"Đăng ký An lần 1: {eventService.RegisterMember(workshop.Id, member1.Id)}");
Console.WriteLine($"Đăng ký An lần 2: {eventService.RegisterMember(workshop.Id, member1.Id)}");
eventService.CheckInMember(workshop.Id, member1.Id);
Console.WriteLine($"Tỷ lệ tham dự: {workshop.AttendanceRate():F0}% ({workshop.CheckedInMemberIds.Count}/{workshop.RegisteredMemberIds.Count})");

Header("4. Xuất báo cáo (Strategy)");
Console.WriteLine(reportService.Generate(new ConsoleReportStrategy()));
Console.WriteLine();
Console.WriteLine(reportService.Generate(new CsvReportStrategy()));

Header("5. Gửi thông báo đa kênh (Factory)");
foreach (var channel in new[] { NotificationChannel.Email, NotificationChannel.Sms, NotificationChannel.Slack })
{
    notificationFactory.Create(channel).Send("admin@eduhub.vn", $"Kiểm tra kênh {channel}");
}

Header("6. Kiểm tra bất biến Domain");
try
{
    Club.Create("   ", "Tên rỗng");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Bắt lỗi tên CLB trống: {ex.Message}");
}

try
{
    eventService.CheckInMember(workshop.Id, member2.Id);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Bắt lỗi check-in chưa đăng ký: {ex.Message}");
}
