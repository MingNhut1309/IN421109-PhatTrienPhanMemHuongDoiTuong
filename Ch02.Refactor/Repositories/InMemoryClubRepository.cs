using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Repositories;

public class InMemoryClubRepository : IClubRepository
{
    private readonly List<Club> _items = new();

    public void Add(Club club)
    {
        ArgumentNullException.ThrowIfNull(club);
        _items.Add(club);
    }

    public Club? GetById(Guid id) => _items.FirstOrDefault(c => c.Id == id);

    public IReadOnlyList<Club> GetAll() => _items.AsReadOnly();
}
