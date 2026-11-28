using EduHub.Ch02.Domain;

namespace Ch02.Refactor.Tests;

public class DomainTests
{
    [Fact]
    public void Club_Create_WithValidName_ReturnsClub()
    {
        // Arrange
        var name = "  Tech Club  ";
        var description = "  CLB công nghệ  ";

        // Act
        var club = Club.Create(name, description);

        // Assert
        Assert.NotEqual(Guid.Empty, club.Id);
        Assert.Equal("Tech Club", club.Name);
        Assert.Equal("CLB công nghệ", club.Description);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Club_Create_WithEmptyName_ThrowsArgumentException(string invalidName)
    {
        // Arrange & Act
        var act = () => Club.Create(invalidName, "Mô tả");

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void Club_Create_WithNameExceedingMaxLength_ThrowsArgumentException()
    {
        // Arrange
        var tooLongName = new string('A', Club.MaxNameLength + 1);

        // Act
        var act = () => Club.Create(tooLongName, "Mô tả");

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(49, true)]
    [InlineData(50, false)]
    [InlineData(55, false)]
    public void Club_HasRoom_ChecksBoundaryAtMaxMembers(int currentCount, bool expected)
    {
        // Arrange
        var club = Club.Create("Tech Club", "Mô tả");

        // Act
        var hasRoom = club.HasRoom(currentCount);

        // Assert
        Assert.Equal(expected, hasRoom);
    }

    [Fact]
    public void Event_Register_NewMember_ReturnsTrue()
    {
        // Arrange
        var ev = Event.Create(Guid.NewGuid(), "Workshop C#", DateTime.Today.AddDays(5));
        var memberId = Guid.NewGuid();

        // Act
        var added = ev.Register(memberId);

        // Assert
        Assert.True(added);
        Assert.Contains(memberId, ev.RegisteredMemberIds);
    }

    [Fact]
    public void Event_Register_SameMemberTwice_ReturnsFalse()
    {
        // Arrange
        var ev = Event.Create(Guid.NewGuid(), "Workshop C#", DateTime.Today.AddDays(5));
        var memberId = Guid.NewGuid();
        ev.Register(memberId);

        // Act
        var addedAgain = ev.Register(memberId);

        // Assert
        Assert.False(addedAgain);
        Assert.Single(ev.RegisteredMemberIds);
    }

    [Fact]
    public void Event_CheckIn_RegisteredMember_RecordsAttendance()
    {
        // Arrange
        var ev = Event.Create(Guid.NewGuid(), "Workshop C#", DateTime.Today.AddDays(5));
        var memberId = Guid.NewGuid();
        ev.Register(memberId);

        // Act
        ev.CheckIn(memberId);

        // Assert
        Assert.Contains(memberId, ev.CheckedInMemberIds);
        Assert.Equal(100.0, ev.AttendanceRate());
    }

    [Fact]
    public void Event_CheckIn_UnregisteredMember_ThrowsInvalidOperationException()
    {
        // Arrange
        var ev = Event.Create(Guid.NewGuid(), "Workshop C#", DateTime.Today.AddDays(5));
        var unregisteredId = Guid.NewGuid();

        // Act
        var act = () => ev.CheckIn(unregisteredId);

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }
}
