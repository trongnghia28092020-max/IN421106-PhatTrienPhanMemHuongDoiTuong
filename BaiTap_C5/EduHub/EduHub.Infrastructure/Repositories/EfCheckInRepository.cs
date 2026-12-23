using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using EduHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Repositories;

public sealed class EfCheckInRepository(EduHubDbContext db) : ICheckInRepository
{
    public Task<CheckIn?> GetByRegistrationIdAsync(
        Guid registrationId,
        CancellationToken ct = default)
        => db.CheckIns.SingleOrDefaultAsync(x => x.RegistrationId == registrationId, ct);

    public void Add(CheckIn checkIn) => db.CheckIns.Add(checkIn);
}
