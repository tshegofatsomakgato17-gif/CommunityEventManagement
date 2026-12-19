using CommunityEventManagement.Services;

namespace CommunityEventManagement;

internal class Program
{
    private static readonly EventService EventService = new();

    private static void Main()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n==================================");
            Console.WriteLine(" COMMUNITY EVENT MANAGEMENT");
            Console.WriteLine("==================================");
            Console.WriteLine("1. Add Event");
            Console.WriteLine("2. View Events");
            Console.WriteLine("3. Register Attendee");
            Console.WriteLine("4. Cancel Event");
            Console.WriteLine("5. Exit");
            Console.Write("Select an option: ");

            string choice = Console.ReadLine() ?? string.Empty;

            switch (choice)
            {
                case "1":
                    AddEvent();
                    break;

                case "2":
                    ViewEvents();
                    break;

                case "3":
                    RegisterAttendee();
                    break;

                case "4":
                    CancelEvent();
                    break;

                case "5":
                    running = false;
                    Console.WriteLine("Thank you for using Community Event Management.");
                    break;

                default:
                    Console.WriteLine("Invalid option. Please select a number from 1 to 5.");
                    break;
            }
        }
    }

    private static void AddEvent()
    {
        Console.Write("\nEnter event name: ");
        string name = Console.ReadLine() ?? string.Empty;

        Console.Write("Enter event location: ");
        string location = Console.ReadLine() ?? string.Empty;

        Console.Write("Enter event capacity: ");
        string capacityInput = Console.ReadLine() ?? string.Empty;

        if (!int.TryParse(capacityInput, out int capacity))
        {
            Console.WriteLine("Invalid capacity. Please enter a valid whole number.");
            return;
        }

        try
        {
            var newEvent = EventService.AddEvent(name, location, capacity);

            Console.WriteLine($"\nEvent '{newEvent.Name}' added successfully!");
            Console.WriteLine($"Event ID: {newEvent.Id}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Could not add event: {ex.Message}");
        }
    }

    private static void ViewEvents()
    {
        Console.WriteLine("\n========== REGISTERED EVENTS ==========");

        var events = EventService.GetAllEvents();

        if (events.Count == 0)
        {
            Console.WriteLine("No events have been added yet.");
            return;
        }

        foreach (var currentEvent in events)
        {
            string status = currentEvent.IsCancelled ? "Cancelled" : "Active";

            Console.WriteLine($"\nEvent ID: {currentEvent.Id}");
            Console.WriteLine($"Name: {currentEvent.Name}");
            Console.WriteLine($"Location: {currentEvent.Location}");
            Console.WriteLine($"Capacity: {currentEvent.Capacity}");
            Console.WriteLine($"Attendees: {currentEvent.AttendeeCount}");
            Console.WriteLine($"Status: {status}");
        }
    }

    private static void RegisterAttendee()
    {
        Console.Write("\nEnter the event ID: ");
        string input = Console.ReadLine() ?? string.Empty;

        if (!int.TryParse(input, out int eventId))
        {
            Console.WriteLine("Invalid event ID. Please enter a valid whole number.");
            return;
        }

        bool registered = EventService.RegisterAttendee(eventId);

        if (registered)
        {
            Console.WriteLine("Attendee registered successfully!");
        }
        else
        {
            Console.WriteLine("Registration failed. Check that the event exists, is active, and has available capacity.");
        }
    }

    private static void CancelEvent()
    {
        Console.Write("\nEnter the event ID to cancel: ");
        string input = Console.ReadLine() ?? string.Empty;

        if (!int.TryParse(input, out int eventId))
        {
            Console.WriteLine("Invalid event ID. Please enter a valid whole number.");
            return;
        }

        bool cancelled = EventService.CancelEvent(eventId);

        if (cancelled)
        {
            Console.WriteLine("Event cancelled successfully.");
        }
        else
        {
            Console.WriteLine("Cancellation failed. The event may not exist or may already be cancelled.");
        }
    }
}