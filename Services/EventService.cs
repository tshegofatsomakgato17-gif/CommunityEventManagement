using CommunityEventManagement.Models;

namespace CommunityEventManagement.Services;

public class EventService
{
    private readonly List<Event> _events = [];
    private int _nextEventId = 1;

    public Event AddEvent(string name, string location, int capacity)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Event name cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(location))
        {
            throw new ArgumentException("Event location cannot be empty.");
        }

        if (capacity <= 0)
        {
            throw new ArgumentException("Event capacity must be greater than zero.");
        }

        var newEvent = new Event(
            _nextEventId++,
            name.Trim(),
            location.Trim(),
            capacity);

        _events.Add(newEvent);

        return newEvent;
    }

    public IReadOnlyList<Event> GetAllEvents()
    {
        return _events.AsReadOnly();
    }

    public Event? GetEventById(int eventId)
    {
        return _events.FirstOrDefault(e => e.Id == eventId);
    }

    public bool RegisterAttendee(int eventId)
    {
        var selectedEvent = GetEventById(eventId);

        if (selectedEvent is null)
        {
            return false;
        }

        return selectedEvent.RegisterAttendee();
    }

    public bool CancelEvent(int eventId)
    {
        var selectedEvent = GetEventById(eventId);

        if (selectedEvent is null || selectedEvent.IsCancelled)
        {
            return false;
        }

        selectedEvent.Cancel();

        return true;
    }
}