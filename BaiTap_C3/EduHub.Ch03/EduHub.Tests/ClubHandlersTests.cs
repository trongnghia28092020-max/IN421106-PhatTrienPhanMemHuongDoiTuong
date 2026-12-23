using EduHub.Application.Clubs;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using Moq;

namespace EduHub.Tests;

public class ClubHandlersTests
{
    [Fact]
    public async Task CreateClub_WithValidName_ReturnsCreatedClub()
    {
        // Arrange
        var mockRepo = new Mock<IClubRepository>();
        var handler = new CreateClubCommandHandler(mockRepo.Object);
        var command = new CreateClubCommand("Tech Club", "Câu lạc bộ công nghệ");

        // Act
        var result = await handler.HandleAsync(command);

        // Assert
        Assert.Equal("Tech Club", result.Name);
        mockRepo.Verify(r => r.AddAsync(It.IsAny<Club>(), default), Times.Once);
    }

    [Fact]
    public async Task CreateClub_WithEmptyName_ThrowsException()
    {
        // Arrange
        var mockRepo = new Mock<IClubRepository>();
        var handler = new CreateClubCommandHandler(mockRepo.Object);
        var command = new CreateClubCommand("", "Description");

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => handler.HandleAsync(command));
        mockRepo.Verify(r => r.AddAsync(It.IsAny<Club>(), default), Times.Never);
    }

    [Fact]
    public async Task GetClubById_WhenIdExists_ReturnsCorrectClub()
    {
        // Arrange
        var club = Club.Create("Tech Club", "Câu lạc bộ công nghệ");
        var mockRepo = new Mock<IClubRepository>();
        mockRepo.Setup(r => r.GetByIdAsync(club.Id, default)).ReturnsAsync(club);
        var handler = new GetClubByIdQueryHandler(mockRepo.Object);

        // Act
        var result = await handler.HandleAsync(new GetClubByIdQuery(club.Id));

        // Assert
        Assert.NotNull(result);
        Assert.Equal(club.Id, result!.Id);
    }

    [Fact]
    public async Task GetClubById_WhenIdDoesNotExist_ReturnsNull()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();
        var mockRepo = new Mock<IClubRepository>();
        mockRepo.Setup(r => r.GetByIdAsync(nonExistentId, default)).ReturnsAsync((Club?)null);
        var handler = new GetClubByIdQueryHandler(mockRepo.Object);

        // Act
        var result = await handler.HandleAsync(new GetClubByIdQuery(nonExistentId));

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteClub_WhenIdDoesNotExist_ThrowsKeyNotFoundException()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();
        var mockRepo = new Mock<IClubRepository>();
        mockRepo.Setup(r => r.GetByIdAsync(nonExistentId, default)).ReturnsAsync((Club?)null);
        var handler = new DeleteClubCommandHandler(mockRepo.Object);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => handler.HandleAsync(new DeleteClubCommand(nonExistentId)));
        mockRepo.Verify(r => r.DeleteAsync(It.IsAny<Guid>(), default), Times.Never);
    }
}