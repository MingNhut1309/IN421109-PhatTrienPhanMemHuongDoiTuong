using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Repositories;

public class InMemoryMemberRepository : IMemberRepository
{
    private readonly List<Member> _items = new();

    public void Add(Member member)
    {
        ArgumentNullException.ThrowIfNull(member);
        _items.Add(member);
    }

    public IReadOnlyList<Member> GetByClubId(Guid clubId)
        => _items.Where(m => m.ClubId == clubId).ToList().AsReadOnly();

    public int CountByClub(Guid clubId) => _items.Count(m => m.ClubId == clubId);
}
