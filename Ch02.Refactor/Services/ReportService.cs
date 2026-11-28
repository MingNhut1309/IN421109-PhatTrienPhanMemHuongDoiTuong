using EduHub.Ch02.Patterns.Strategies;
using EduHub.Ch02.Repositories;

namespace EduHub.Ch02.Services;

public class ReportService : IReportService
{
    private readonly IClubRepository _clubs;
    private readonly IMemberRepository _members;
    private readonly IEventRepository _events;

    public ReportService(IClubRepository clubs, IMemberRepository members, IEventRepository events)
    {
        _clubs = clubs ?? throw new ArgumentNullException(nameof(clubs));
        _members = members ?? throw new ArgumentNullException(nameof(members));
        _events = events ?? throw new ArgumentNullException(nameof(events));
    }

    public string Generate(IReportStrategy strategy)
    {
        ArgumentNullException.ThrowIfNull(strategy);

        var stats = _clubs.GetAll().Select(c => new ClubStat(
            c.Name,
            _members.CountByClub(c.Id),
            _events.GetByClubId(c.Id).Count));

        return strategy.Format(stats);
    }
}
