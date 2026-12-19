using System;

class Program
{
    static List<string> eventNames = new List<string>();
    static List<string> eventLocations = new List<string>();
    static List<int> eventCapacities = new List<int>();
    static List<int> attendeeCounts = new List<int>();
    static List<bool> eventCancelled = new List<bool>();

    static int totalEvents = 0;

    static void Main(string[] args)
    {
        Console.WriteLine("==================================");
        Console.WriteLine(" COMMUNITY EVENT MANAGEMENT SYSTEM");
        Console.WriteLine("==================================");

        while (true)
        {
            Console.WriteLine("\n1. Add Event");
            Console.WriteLine("2. View Events");
            Console.WriteLine("3. Register Attendee");
            Console.WriteLine("4. Cancel Event");
            Console.WriteLine("5. Exit");

            Console.Write("\nChoose an option: ");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("Enter event name: ");
                string name = Console.ReadLine();

                Console.Write("Enter event location: ");
                string location = Console.ReadLine();

                Console.Write("Enter event capacity: ");
                int capacity = Convert.ToInt32(Console.ReadLine());

                eventNames.Add(name);
                eventLocations.Add(location);
                eventCapacities.Add(capacity);
                attendeeCounts.Add(0);
                eventCancelled.Add(false);

                totalEvents++;

                Console.WriteLine("Event added successfully!");
            }
            else if (choice == "2")
            {
                Console.WriteLine("\n===== ALL EVENTS =====");

                for (int i = 0; i < eventNames.Count; i++)
                {
                    Console.WriteLine("\nEvent Number: " + (i + 1));
                    Console.WriteLine("Name: " + eventNames[i]);
                    Console.WriteLine("Location: " + eventLocations[i]);
                    Console.WriteLine("Capacity: " + eventCapacities[i]);
                    Console.WriteLine("Attendees: " + attendeeCounts[i]);
                    Console.WriteLine("Cancelled: " + eventCancelled[i]);
                }

                Console.WriteLine("\nTotal Events: " + totalEvents);
            }
            else if (choice == "3")
            {
                Console.Write("Enter event number: ");
                int eventNumber = Convert.ToInt32(Console.ReadLine());

                int index = eventNumber - 1;

                if (index >= 0 && index < eventNames.Count)
                {
                    if (eventCancelled[index] == false)
                    {
                        if (attendeeCounts[index] < eventCapacities[index])
                        {
                            attendeeCounts[index] = attendeeCounts[index] + 1;
                            Console.WriteLine("Attendee registered successfully!");
                        }
                        else
                        {
                            Console.WriteLine("Event is full!");
                        }
                    }
                    else
                    {
                        Console.WriteLine("This event has been cancelled!");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid event number!");
                }
            }
            else if (choice == "4")
            {
                Console.Write("Enter event number to cancel: ");
                int eventNumber = Convert.ToInt32(Console.ReadLine());

                int index = eventNumber - 1;

                if (index >= 0 && index < eventNames.Count)
                {
                    eventCancelled[index] = true;
                    Console.WriteLine("Event cancelled successfully!");
                }
                else
                {
                    Console.WriteLine("Invalid event number!");
                }
            }
            else if (choice == "5")
            {
                Console.WriteLine("Thank you for using the system!");
                break;
            }
            else
            {
                Console.WriteLine("Invalid option!");
            }
        }
    }
}