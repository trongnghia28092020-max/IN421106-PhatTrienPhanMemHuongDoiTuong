namespace EduHub.Ch02.Tests.Domain;

using EduHub.Ch02.Domain;
using Xunit;

public class ClubTests
{
    [Fact]
    public void Create_WithValidData_ReturnsClubWithIdAndName()
    {
        // Arrange
        const string name = "Tech Club";
        const string desc = "Câu lạc bộ công nghệ";

        // Act
        var club = Club.Create(name, desc);

        // Assert
        Assert.Equal(name, club.Name);
        Assert.NotEqual(Guid.Empty, club.Id);
    }

    [Fact]
    public void Create_EmptyName_ThrowsArgumentException()
    {
        // Arrange
        const string emptyName = "   ";

        // Act
        var act = () => Club.Create(emptyName, "Mô tả");

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void AddMember_DuplicateMember_ThrowsInvalidOperationException()
    {
        // Arrange
        var club = Club.Create("Tech Club", "Mô tả");
        var member = Member.Create("Nguyễn Văn An", "an@student.dthu.edu.vn", "0024410001");
        club.AddMember(member);

        // Act
        var act = () => club.AddMember(member);

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }
}