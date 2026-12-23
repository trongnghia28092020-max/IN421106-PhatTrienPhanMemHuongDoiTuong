using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using EduHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Repositories;

public class EfRegistrationRepository(EduHubDbContext db) : IRegistrationRepository
{
    public async Task<IReadOnlyList<Registration>> GetByEventIdAsync(
        Guid eventId,
        CancellationToken ct = default)
        => await db.Registrations
            .AsNoTracking()
            .Where(r => r.EventId == eventId)
            .OrderByDescending(r => r.RegisteredAt)
            .ToListAsync(ct);

    public Task<Registration?> GetByIdAsync(Guid registrationId, CancellationToken ct = default)
        => db.Registrations.FirstOrDefaultAsync(r => r.Id == registrationId, ct);

    public Task<bool> MemberExistsAsync(Guid memberId, CancellationToken ct = default)
        => db.Members.AnyAsync(m => m.Id == memberId, ct);

    public Task<bool> ExistsAsync(Guid memberId, Guid eventId, CancellationToken ct = default)
        => db.Registrations.AnyAsync(
            r => r.MemberId == memberId && r.EventId == eventId && r.Status != "Cancelled",
            ct);

    public Task<int> CountActiveByEventIdAsync(Guid eventId, CancellationToken ct = default)
        => db.Registrations.CountAsync(
            r => r.EventId == eventId && r.Status != "Cancelled",
            ct);

    public void Add(Registration registration) => db.Registrations.Add(registration);
}