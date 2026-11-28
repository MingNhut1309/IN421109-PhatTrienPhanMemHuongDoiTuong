using EduHub.Domain.Abstractions;
using EduHub.Infrastructure.Persistence;

namespace EduHub.Infrastructure.Repositories;

public class EfUnitOfWork(EduHubDbContext db) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => db.SaveChangesAsync(ct);
}
