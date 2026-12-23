using EduHub.Domain.Entities;

namespace EduHub.Domain.Interfaces;

public interface IRegistrationRepository
{
    Task<IReadOnlyList<Registration>> GetByEventIdAsync(Guid eventId, CancellationToken ct = default);
    Task<Registration?> GetByIdAsync(Guid registrationId, CancellationToken ct = default);
    Task<bool> MemberExistsAsync(Guid memberId, CancellationToken ct = default);
    Task<bool> ExistsAsync(Guid memberId, Guid eventId, CancellationToken ct = default);
    Task<int> CountActiveByEventIdAsync(Guid eventId, CancellationToken ct = default);
    void Add(Registration registration);
}