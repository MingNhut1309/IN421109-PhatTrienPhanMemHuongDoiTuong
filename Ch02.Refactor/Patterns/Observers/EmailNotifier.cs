using EduHub.Ch02.Domain;
using EduHub.Ch02.Notifications;

namespace EduHub.Ch02.Patterns.Observers;

public class EmailNotifier : IEventObserver
{
    private readonly INotificationService _notificationService;

    public EmailNotifier(INotificationService notificationService)
    {
        _notificationService = notificationService ?? throw new ArgumentNullException(nameof(notificationService));
    }

    public void OnEventCreated(Event ev, Club club, IReadOnlyList<Member> members)
    {
        foreach (var member in members)
        {
            _notificationService.Send(
                member.Email,
                $"CLB {club.Name} có sự kiện mới: '{ev.Title}' lúc {ev.Date:dd/MM/yyyy HH:mm}.");
        }
    }
}
