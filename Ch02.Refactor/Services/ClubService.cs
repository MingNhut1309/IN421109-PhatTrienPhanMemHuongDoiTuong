using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;
using EduHub.Ch02.Notifications;
using EduHub.Ch02.Repositories;

namespace EduHub.Ch02.Services;

public class ClubService : IClubService
{
    private readonly IClubRepository _clubs;
    private readonly IMemberRepository _members;
    private readonly IAppLogger _logger;
    private readonly INotificationServiceFactory _notificationFactory;

    public ClubService(
        IClubRepository clubs,
        IMemberRepository members,
        IAppLogger logger,
        INotificationServiceFactory notificationFactory)
    {
        _clubs = clubs ?? throw new ArgumentNullException(nameof(clubs));
        _members = members ?? throw new ArgumentNullException(nameof(members));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _notificationFactory = notificationFactory ?? throw new ArgumentNullException(nameof(notificationFactory));
    }

    public Club CreateClub(
        string name,
        string description,
        string presidentEmail,
        NotificationChannel channel = NotificationChannel.Email)
    {
        var club = Club.Create(name, description);
        _clubs.Add(club);
        _logger.Info($"Đã tạo CLB '{club.Name}'");

        var notifier = _notificationFactory.Create(channel);
        notifier.Send(presidentEmail, $"CLB '{club.Name}' đã được khởi tạo thành công.");
        return club;
    }

    public Member AddMember(Guid clubId, string name, string email)
    {
        var club = _clubs.GetById(clubId)
            ?? throw new InvalidOperationException("Không tìm thấy CLB.");

        var currentCount = _members.CountByClub(clubId);
        if (!club.HasRoom(currentCount))
            throw new InvalidOperationException($"CLB '{club.Name}' đã đạt giới hạn {Club.MaxMembers} thành viên.");

        var member = new Member
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Email = email.Trim(),
            ClubId = clubId
        };

        _members.Add(member);
        _logger.Info($"Đã thêm '{member.Name}' vào CLB '{club.Name}'");

        _notificationFactory.Create(NotificationChannel.Email)
            .Send(member.Email, $"Chào mừng bạn gia nhập {club.Name}.");
        _notificationFactory.Create(NotificationChannel.Slack)
            .Send($"#{club.Name}", $"{member.Name} vừa gia nhập CLB.");

        return member;
    }

    public IReadOnlyList<Club> GetAllClubs() => _clubs.GetAll();
}
