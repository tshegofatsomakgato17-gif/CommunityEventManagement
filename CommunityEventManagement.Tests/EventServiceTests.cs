using CommunityEventManagement.Services;

namespace CommunityEventManagement.Tests;

public class EventServiceTests
{
    [Fact]
    public void AddEvent_WithValidDetails_CreatesEventSuccessfully()
    {
        // Arrange
        var service = new EventService();

        // Act
        var newEvent = service.AddEvent(
            "Community Fun Day",
            "Soweto",
            50);

        // Assert
        Assert.Equal(1, newEvent.Id);
        Assert.Equal("Community Fun Day", newEvent.Name);
        Assert.Equal("Soweto", newEvent.Location);
        Assert.Equal(50, newEvent.Capacity);
    }

    [Fact]
    public void AddEvent_WithExtraSpaces_TrimsEventDetails()
    {
        // Arrange
        var service = new EventService();

        // Act
        var newEvent = service.AddEvent(
            "  Community Fun Day  ",
            "  Soweto  ",
            50);

        // Assert
        Assert.Equal("Community Fun Day", newEvent.Name);
        Assert.Equal("Soweto", newEvent.Location);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void AddEvent_WithEmptyName_ThrowsArgumentException(string name)
    {
        // Arrange
        var service = new EventService();

        // Act
        var exception = Assert.Throws<ArgumentException>(() =>
            service.AddEvent(name, "Soweto", 50));

        // Assert
        Assert.Equal("Event name cannot be empty.", exception.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void AddEvent_WithEmptyLocation_ThrowsArgumentException(string location)
    {
        // Arrange
        var service = new EventService();

        // Act
        var exception = Assert.Throws<ArgumentException>(() =>
            service.AddEvent("Community Fun Day", location, 50));

        // Assert
        Assert.Equal("Event location cannot be empty.", exception.Message);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void AddEvent_WithInvalidCapacity_ThrowsArgumentException(int capacity)
    {
        // Arrange
        var service = new EventService();

        // Act
        var exception = Assert.Throws<ArgumentException>(() =>
            service.AddEvent("Community Fun Day", "Soweto", capacity));

        // Assert
        Assert.Equal("Event capacity must be greater than zero.", exception.Message);
    }

    [Fact]
    public void GetEventById_WithExistingId_ReturnsCorrectEvent()
    {
        // Arrange
        var service = new EventService();
        var newEvent = service.AddEvent("Community Fun Day", "Soweto", 50);

        // Act
        var result = service.GetEventById(newEvent.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Community Fun Day", result.Name);
    }

    [Fact]
    public void GetEventById_WithUnknownId_ReturnsNull()
    {
        // Arrange
        var service = new EventService();

        // Act
        var result = service.GetEventById(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void RegisterAttendee_WithValidEventId_ReturnsTrue()
    {
        // Arrange
        var service = new EventService();
        var newEvent = service.AddEvent("Community Fun Day", "Soweto", 50);

        // Act
        bool result = service.RegisterAttendee(newEvent.Id);

        // Assert
        Assert.True(result);
        Assert.Equal(1, newEvent.AttendeeCount);
    }

    [Fact]
    public void RegisterAttendee_WithUnknownEventId_ReturnsFalse()
    {
        // Arrange
        var service = new EventService();

        // Act
        bool result = service.RegisterAttendee(999);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void CancelEvent_WithValidEventId_ReturnsTrue()
    {
        // Arrange
        var service = new EventService();
        var newEvent = service.AddEvent("Community Fun Day", "Soweto", 50);

        // Act
        bool result = service.CancelEvent(newEvent.Id);

        // Assert
        Assert.True(result);
        Assert.True(newEvent.IsCancelled);
    }

    [Fact]
    public void CancelEvent_WithUnknownEventId_ReturnsFalse()
    {
        // Arrange
        var service = new EventService();

        // Act
        bool result = service.CancelEvent(999);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void CancelEvent_WhenAlreadyCancelled_ReturnsFalse()
    {
        // Arrange
        var service = new EventService();
        var newEvent = service.AddEvent("Community Fun Day", "Soweto", 50);
        service.CancelEvent(newEvent.Id);

        // Act
        bool result = service.CancelEvent(newEvent.Id);

        // Assert
        Assert.False(result);
    }
}
