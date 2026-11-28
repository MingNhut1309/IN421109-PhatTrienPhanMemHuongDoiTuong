using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Infrastructure.Repositories;

/// <summary>Kho CLB lưu tạm trong bộ nhớ cho Chương 3.</summary>
public class InMemoryClubRepository : IClubRepository
{
    private static readonly List<Club> _clubs = new();
    private static readonly Lock _lock = new();

    public Task<IEnumerable<Club>> GetAllAsync(CancellationToken ct = default)
    {
        lock (_lock)
        {
            return Task.FromResult<IEnumerable<Club>>(_clubs.ToList());
        }
    }

    public Task<Club?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        lock (_lock)
        {
            return Task.FromResult(_clubs.FirstOrDefault(c => c.Id == id));
        }
    }

    public Task AddAsync(Club club, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(club);
        lock (_lock)
        {
            _clubs.Add(club);
        }
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Club club, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(club);
        lock (_lock)
        {
            var index = _clubs.FindIndex(c => c.Id == club.Id);
            if (index < 0)
                throw new KeyNotFoundException($"Không tìm thấy CLB {club.Id}.");
            _clubs[index] = club;
        }
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        lock (_lock)
        {
            var index = _clubs.FindIndex(c => c.Id == id);
            if (index < 0)
                throw new KeyNotFoundException($"Không tìm thấy CLB {id}.");
            _clubs.RemoveAt(index);
        }
        return Task.CompletedTask;
    }
}
