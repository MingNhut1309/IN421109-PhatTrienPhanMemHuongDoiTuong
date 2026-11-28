using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;
using EduHub.Ch02.Patterns.Observers;
using EduHub.Ch02.Repositories;

namespace EduHub.Ch02.Services;

public class EventService : IEventService
{
    private readonly IClubRepository _clubs;
    private readonly IMemberRepository _members;
    private readonly IEventRepository _events;
    private readonly IAppLogger _logger;
    private readonly List<IEventObserver> _observers = new();

    public EventService(
        IClubRepository clubs,
        IMemberRepository members,
        IEventRepository events,
        IAppLogger logger)
    {
        _clubs = clubs ?? throw new ArgumentNullException(nameof(clubs));
        _members = members ?? throw new ArgumentNullException(nameof(members));
        _events = events ?? throw new ArgumentNullException(nameof(events));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public void Subscribe(IEventObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        if (!_observers.Contains(observer))
            _observers.Add(observer);
    }

    public void Unsubscribe(IEventObserver observer) => _observers.Remove(observer);

    public Event CreateEvent(Guid clubId, string title, DateTime date)
    {
        var club = _clubs.GetById(clubId)
            ?? throw new InvalidOperationException("Không tìm thấy CLB.");

        var ev = Event.Create(clubId, title, date);
        _events.Add(ev);
        _logger.Info($"Đã tạo sự kiện '{ev.Title}' cho CLB '{club.Name}'");

        var clubMembers = _members.GetByClubId(clubId);
        foreach (var observer in _observers)
            observer.OnEventCreated(ev, club, clubMembers);

        return ev;
    }

    public bool RegisterMember(Guid eventId, Guid memberId)
    {
        var ev = _events.GetById(eventId)
            ?? throw new InvalidOperationException("Không tìm thấy sự kiện.");
        return ev.Register(memberId);
    }

    public void CheckInMember(Guid eventId, Guid memberId)
    {
        var ev = _events.GetById(eventId)
            ?? throw new InvalidOperationException("Không tìm thấy sự kiện.");
        ev.CheckIn(memberId);
    }
}
