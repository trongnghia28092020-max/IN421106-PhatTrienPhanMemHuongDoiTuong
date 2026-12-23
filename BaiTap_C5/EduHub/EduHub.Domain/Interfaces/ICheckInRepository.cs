using EduHub.Domain.Entities;

namespace EduHub.Domain.Interfaces;

public interface ICheckInRepository
{
    Task<CheckIn?> GetByRegistrationIdAsync(Guid registrationId, CancellationToken ct = default);
    void Add(CheckIn checkIn);
}
