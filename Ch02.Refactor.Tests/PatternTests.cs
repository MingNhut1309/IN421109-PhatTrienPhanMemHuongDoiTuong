using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;
using EduHub.Ch02.Notifications;
using EduHub.Ch02.Patterns.Observers;
using EduHub.Ch02.Patterns.Strategies;
using EduHub.Ch02.Repositories;
using EduHub.Ch02.Services;

namespace Ch02.Refactor.Tests;

public class PatternTests
{
    private sealed class FakeLogger : IAppLogger
    {
        public List<string> Logs { get; } = new();
        public void Info(string message) => Logs.Add(message);
        public void Error(string message) => Logs.Add($"ERROR: {message}");
    }

    private sealed class FakeNotificationService : INotificationService
    {
        public List<(string Recipient, string Message)> Sent { get; } = new();
        public void Send(string recipient, string message) => Sent.Add((recipient, message));
    }

    [Theory]
    [InlineData(NotificationChannel.Email, typeof(EmailNotificationService))]
    [InlineData(NotificationChannel.Sms, typeof(SmsNotificationService))]
    [InlineData(NotificationChannel.Slack, typeof(SlackNotificationService))]
    public void Factory_Create_ReturnsExpectedServiceType(NotificationChannel channel, Type expectedType)
    {
        // Arrange
        var factory = new NotificationServiceFactory();

        // Act
        var service = factory.Create(channel);

        // Assert
        Assert.IsType(expectedType, service);
    }

    [Fact]
    public void Decorator_LoggingClubRepository_LogsAndDelegatesToInner()
    {
        // Arrange
        var inner = new InMemoryClubRepository();
        var logger = new FakeLogger();
        var decorated = new LoggingClubRepository(inner, logger);
        var club = Club.Create("AI Club", "Nghiên cứu AI");

        // Act
        decorated.Add(club);
        var loaded = decorated.GetById(club.Id);
        var all = decorated.GetAll();

        // Assert
        Assert.NotNull(loaded);
        Assert.Equal(club.Id, loaded.Id);
        Assert.Single(all);
        Assert.Equal(3, logger.Logs.Count);
    }

    [Fact]
    public void Strategy_ConsoleAndCsv_FormatSameStatsDifferently()
    {
        // Arrange
        var stats = new[] { new ClubStat("Tech Club", 12, 3) };
        IReportStrategy consoleStrategy = new ConsoleReportStrategy();
        IReportStrategy csvStrategy = new CsvReportStrategy();

        // Act
        var consoleOutput = consoleStrategy.Format(stats);
        var csvOutput = csvStrategy.Format(stats);

        // Assert
        Assert.Contains("Tech Club", consoleOutput);
        Assert.Contains("Thành viên: 12", consoleOutput);
        Assert.StartsWith("ClubName,MemberCount,EventCount", csvOutput);
        Assert.Contains("Tech Club,12,3", csvOutput);
    }

    [Fact]
    public void Observer_EventService_NotifiesSubscribedObserversOnCreateEvent()
    {
        // Arrange
        var clubRepo = new InMemoryClubRepository();
        var memberRepo = new InMemoryMemberRepository();
        var eventRepo = new InMemoryEventRepository();
        var logger = new FakeLogger();
        var fakeEmail = new FakeNotificationService();

        var club = Club.Create("Dev Club", "Lập trình");
        clubRepo.Add(club);
        memberRepo.Add(new Member { Id = Guid.NewGuid(), Name = "An", Email = "an@dthu.edu.vn", ClubId = club.Id });
        memberRepo.Add(new Member { Id = Guid.NewGuid(), Name = "Bình", Email = "binh@dthu.edu.vn", ClubId = club.Id });

        var eventService = new EventService(clubRepo, memberRepo, eventRepo, logger);
        eventService.Subscribe(new LogNotifier(logger));
        eventService.Subscribe(new EmailNotifier(fakeEmail));

        // Act
        eventService.CreateEvent(club.Id, "Clean Code", DateTime.Today.AddDays(3));

        // Assert
        Assert.Equal(2, fakeEmail.Sent.Count);
        Assert.Contains(logger.Logs, l => l.Contains("Clean Code") && l.Contains("2 thành viên"));
    }
}
