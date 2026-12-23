using EduHub.Application.Common.Exceptions;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using EduHub.Infrastructure.Persistence;
using EduHub.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.CheckIns;

public sealed class CheckInService(
    IEventRepository events,
    IRegistrationRepository registrations,
    ICheckInRepository checkIns,
    QrTokenService qrTokens,
    EduHubDbContext db)
{
    public async Task<CheckIn> CheckInAsync(
        Guid eventId,
        Guid memberId,
        string qrToken,
        CancellationToken ct = default)
    {
        var eventEntity = await events.GetByIdAsync(eventId, ct);
        if (eventEntity is null)
            throw new BadRequestException("Sự kiện không tồn tại.");

        var qrPayload = qrTokens.Validate(qrToken);
        if (qrPayload is null || qrPayload.EventId != eventId)
            throw new ForbiddenException("QR token không hợp lệ hoặc không thuộc sự kiện này.");

        var registration = await db.Registrations
            .SingleOrDefaultAsync(x => x.MemberId == memberId && x.EventId == eventId, ct);
        if (registration is null || registration.Status == "Cancelled")
            throw new ForbiddenException("Thành viên chưa đăng ký hoặc đăng ký đã bị hủy.");

        var existing = await checkIns.GetByRegistrationIdAsync(registration.Id, ct);
        if (existing is not null)
            throw new ConflictException("Thành viên đã check-in cho sự kiện này.");

        var checkIn = CheckIn.CreateForRegistration(registration.Id);
        checkIns.Add(checkIn);
        await db.SaveChangesAsync(ct);
        return checkIn;
    }
}
