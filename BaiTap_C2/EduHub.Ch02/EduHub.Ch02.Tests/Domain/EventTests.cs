namespace EduHub.Ch02.Tests.Domain;

using EduHub.Ch02.Domain;
using Xunit;

public class EventTests
{
    [Theory]
    [InlineData(0, true)]
    [InlineData(49, true)]
    [InlineData(50, false)]
    public void HasCapacity_BoundaryValues_ReturnsExpected(int registeredCount, bool expected)
    {
        // Arrange
        var ev = Event.Create(Guid.NewGuid(), "Workshop AI", DateTime.Now.AddDays(3), 50, true);

        // Act
        var result = ev.HasCapacity(registeredCount);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Create_NonPositiveCapacity_ThrowsArgumentException()
    {
        // Arrange & Act
        var act = () => Event.Create(Guid.NewGuid(), "Workshop AI", DateTime.Now.AddDays(3), 0, false);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void Confirm_CancelledRegistration_ThrowsInvalidOperationException()
    {
        // Arrange
        var reg = Registration.Create(Guid.NewGuid(), Guid.NewGuid());
        reg.Cancel();

        // Act
        var act = () => reg.Confirm();

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }
}