using EduHub.Domain.Interfaces;

namespace EduHub.Infrastructure.Persistence;

public class EfUnitOfWork(EduHubDbContext db) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => db.SaveChangesAsync(ct);
}