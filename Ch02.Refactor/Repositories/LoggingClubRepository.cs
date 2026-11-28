using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;

namespace EduHub.Ch02.Repositories;

/// <summary>Decorator ghi log mỗi thao tác lên <see cref="IClubRepository"/>.</summary>
public class LoggingClubRepository : IClubRepository
{
    private readonly IClubRepository _inner;
    private readonly IAppLogger _logger;

    public LoggingClubRepository(IClubRepository inner, IAppLogger logger)
    {
        _inner = inner ?? throw new ArgumentNullException(nameof(inner));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public void Add(Club club)
    {
        _inner.Add(club);
        _logger.Info($"[Repo] Đã lưu CLB '{club.Name}' ({club.Id})");
    }

    public Club? GetById(Guid id)
    {
        var club = _inner.GetById(id);
        _logger.Info($"[Repo] Truy vấn CLB {id}: {(club is null ? "không thấy" : club.Name)}");
        return club;
    }

    public IReadOnlyList<Club> GetAll()
    {
        var list = _inner.GetAll();
        _logger.Info($"[Repo] Lấy danh sách CLB ({list.Count} bản ghi)");
        return list;
    }
}
