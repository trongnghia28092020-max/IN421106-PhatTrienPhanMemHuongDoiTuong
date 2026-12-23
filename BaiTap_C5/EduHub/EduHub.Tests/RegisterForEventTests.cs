using EduHub.Application.Commands;
using EduHub.Application.Common.Exceptions;
using EduHub.Application.Services;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace EduHub.Tests;

public class RegisterForEventTests
{
    [Fact]
    public async Task HandleAsync_ValidRequest_CreatesRegistrationAndCommits()
    {
        // Arrange
        var clubId = Guid.NewGuid();
        var ev = Event.Create(
            name: "Workshop .NET",
            clubId: clubId,
            startTime: DateTime.UtcNow.AddDays(5),
            capacity: 10,
            description: "Thực hành .NET 10",
            location: "Hội trường A");
        var member = Member.Create("SV001", "Nguyễn Văn An", "an@dthu.edu.vn");

        var eventsRepo = new Mock<IEventRepository>();
        var regsRepo = new Mock<IRegistrationRepository>();
        var uow = new Mock<IUnitOfWork>();

        eventsRepo
            .Setup(r => r.GetByIdAsync(ev.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ev);
        regsRepo
            .Setup(r => r.MemberExistsAsync(member.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        regsRepo
            .Setup(r => r.ExistsAsync(member.Id, ev.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        regsRepo
            .Setup(r => r.CountActiveByEventIdAsync(ev.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(3);

        var handler = new RegisterForEventCommandHandler(
            eventsRepo.Object,
            regsRepo.Object,
            uow.Object,
            NullLogger<RegisterForEventCommandHandler>.Instance);

        // Act
        var result = await handler.HandleAsync(
            new RegisterForEventCommand(member.Id, ev.Id),
            CancellationToken.None);

        // Assert
        Assert.Equal(ev.Id, result.EventId);
        Assert.Equal(member.Id, result.MemberId);
        Assert.Equal("Confirmed", result.Status);
        regsRepo.Verify(r => r.Add(It.IsAny<Registration>()), Times.Once);
        uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_EventIsFull_ThrowsBusinessRuleException()
    {
        // Arrange
        var ev = Event.Create(
            name: "Hackathon nhỏ",
            clubId: Guid.NewGuid(),
            startTime: DateTime.UtcNow.AddDays(3),
            capacity: 2,
            description: "Sự kiện giới hạn 2 chỗ",
            location: "Phòng Lab");
        var memberId = Guid.NewGuid();

        var eventsRepo = new Mock<IEventRepository>();
        var regsRepo = new Mock<IRegistrationRepository>();
        var uow = new Mock<IUnitOfWork>();

        eventsRepo
            .Setup(r => r.GetByIdAsync(ev.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ev);
        regsRepo
            .Setup(r => r.MemberExistsAsync(memberId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        regsRepo
            .Setup(r => r.ExistsAsync(memberId, ev.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        regsRepo
            .Setup(r => r.CountActiveByEventIdAsync(ev.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(2);

        var handler = new RegisterForEventCommandHandler(
            eventsRepo.Object,
            regsRepo.Object,
            uow.Object,
            NullLogger<RegisterForEventCommandHandler>.Instance);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<BusinessRuleException>(
            () => handler.HandleAsync(
                new RegisterForEventCommand(memberId, ev.Id),
                CancellationToken.None));

        Assert.Equal("Sự kiện đã đạt giới hạn.", ex.Message);
        uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}