namespace CommunityEventManagement.Models;

public class Event
{
    public int Id { get; }
    public string Name { get; }
    public string Location { get; }
    public int Capacity { get; }
    public int AttendeeCount { get; private set; }
    public bool IsCancelled { get; private set; }

    public Event(int id, string name, string location, int capacity)
    {
        Id = id;
        Name = name;
        Location = location;
        Capacity = capacity;
        AttendeeCount = 0;
        IsCancelled = false;
    }

    public bool RegisterAttendee()
    {
        if (IsCancelled || AttendeeCount >= Capacity)
        {
            return false;
        }

        AttendeeCount++;
        return true;
    }

    public void Cancel()
    {
        IsCancelled = true;
    }
}