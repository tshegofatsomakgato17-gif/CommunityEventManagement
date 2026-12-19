using CommunityEventManagement.Models;

namespace CommunityEventManagement.Tests;

public class EventTests
{
    [Fact]
    public void RegisterAttendee_WhenCapacityIsAvailable_IncreasesAttendeeCount()
    {
        // Arrange
        var communityEvent = new Event(1, "Community Fun Day", "Soweto", 2);

        // Act
        bool result = communityEvent.RegisterAttendee();

        // Assert
        Assert.True(result);
        Assert.Equal(1, communityEvent.AttendeeCount);
    }

    [Fact]
    public void RegisterAttendee_WhenCapacityIsFull_ReturnsFalse()
    {
        // Arrange
        var communityEvent = new Event(1, "Community Fun Day", "Soweto", 1);
        communityEvent.RegisterAttendee();

        // Act
        bool result = communityEvent.RegisterAttendee();

        // Assert
        Assert.False(result);
        Assert.Equal(1, communityEvent.AttendeeCount);
    }

    [Fact]
    public void RegisterAttendee_WhenEventIsCancelled_ReturnsFalse()
    {
        // Arrange
        var communityEvent = new Event(1, "Community Fun Day", "Soweto", 5);
        communityEvent.Cancel();

        // Act
        bool result = communityEvent.RegisterAttendee();

        // Assert
        Assert.False(result);
        Assert.Equal(0, communityEvent.AttendeeCount);
    }

    [Fact]
    public void Cancel_WhenCalled_MarksEventAsCancelled()
    {
        // Arrange
        var communityEvent = new Event(1, "Community Fun Day", "Soweto", 5);

        // Act
        communityEvent.Cancel();

        // Assert
        Assert.True(communityEvent.IsCancelled);
    }
}