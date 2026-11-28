using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Repositories;

public class InMemoryEventRepository : IEventRepository
{
    private readonly List<Event> _items = new();

    public void Add(Event ev)
    {
        ArgumentNullException.ThrowIfNull(ev);
        _items.Add(ev);
    }

    public Event? GetById(Guid id) => _items.FirstOrDefault(e => e.Id == id);

    public IReadOnlyList<Event> GetByClubId(Guid clubId)
        => _items.Where(e => e.ClubId == clubId).ToList().AsReadOnly();
}
