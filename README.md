# Community Event Management

## 1. Project Overview

Community Event Management is a C# console application that allows users to manage community events and attendee registrations.

The application supports:
- Adding new events.
- Viewing registered events.
- Registering attendees.
- Cancelling events.
- Validating event information.
- Preventing registrations when an event is full or cancelled.

This project demonstrates the identification and correction of software design problems through refactoring, object-oriented programming principles and automated testing.

## 2. Project Background

The assignment referred to an intentionally poorly designed starter application. However, the starter code was not available on the learning platform or communication channels.

The facilitator was contacted regarding the missing starter code. As it was not received in time, a representative application was created with realistic design and validation problems to demonstrate the required assessment skills.

The original implementation is preserved in the Git history on the `main` branch. The refactoring work is available on the `refactor/event-management` branch.

## 3. Problems Identified in the Original Application

The original implementation contained several design problems:

1. **Parallel lists:** Event names, locations, capacities, attendee counts and cancellation statuses were stored in separate lists. This made the application difficult to maintain and created a risk of inconsistent data.

2. **Poor separation of responsibilities:** The main program handled console presentation, event management and business rules in one place.

3. **Insufficient input validation:** The application used `Convert.ToInt32()` without checking user input. Entering text instead of a number caused an unhandled FormatException and crashed the application.

4. **Missing data validation:** Empty event names, empty locations and invalid capacities were not properly prevented.

5. **Lack of automated tests:** There were no automated tests to verify the application's behaviour.

These problems were documented as GitHub issues.

## 4. Refactored Application Design

The refactored application uses a simple separation of responsibilities.

### Program.cs

Responsible for:
- Displaying the menu.
- Reading user input.
- Displaying application messages.
- Handling invalid console input.
- Calling the EventService.

### Models/Event.cs

Represents an event and stores:
- Event ID.
- Event name.
- Event location.
- Event capacity.
- Attendee count.
- Cancellation status.

The model uses encapsulation to protect important event properties. Attendee registration and cancellation are controlled through methods.

### Services/EventService.cs

Responsible for event-related business operations:
- Creating events.
- Validating event information.
- Retrieving events.
- Finding events by ID.
- Registering attendees.
- Cancelling events.

The service keeps business rules separate from console presentation.

### CommunityEventManagement.Tests

Contains automated xUnit tests for the event model and business service.

## 5. Important Design Decisions

### Dedicated Event Model

A dedicated Event class replaced the original parallel lists.

This groups related event information into one object and reduces the risk of inconsistent data.

### Encapsulation

Properties such as AttendeeCount and IsCancelled have private setters.

This prevents external code from directly changing important event state. Changes happen through the model's methods.

### Service Layer

An EventService was introduced to manage event operations and business rules.

This keeps Program.cs focused on user interaction rather than performing all application operations itself.

### Input and Data Validation

The application uses int.TryParse() when reading numeric input to prevent invalid text from causing an application crash.

The service also rejects:
- Empty event names.
- Empty event locations.
- Zero or negative event capacities.

### Avoiding Unnecessary Design Patterns

The refactored application uses a straightforward model and service structure.

Additional patterns such as repositories, factories or dependency injection were not introduced because the application's current requirements did not justify their complexity.

## 6. Technologies Used

- C#
- .NET 10
- xUnit
- Git
- GitHub

## 7. Project Requirements

Install the .NET 10 SDK before building or running the application.

## 8. How to Run the Application

Open a terminal in the project directory.

Restore dependencies:

```bash
dotnet restore
```

Build the application:

```bash
dotnet build
```

Run the application:

```bash
dotnet run --project CommunityEventManagement.csproj
```

## 9. How to Run Automated Tests

Run the following command from the project root:

```bash
dotnet test CommunityEventManagement.Tests/CommunityEventManagement.Tests.csproj
```

The current automated test results are:

- Total tests: 19
- Passed: 19
- Failed: 0
- Skipped: 0

The tests cover event creation, validation, attendee registration, capacity restrictions, event cancellation and event retrieval.

## 10. Assumptions

- Each event receives a unique ID when created.
- Event capacity must be greater than zero.
- Event names and locations cannot be empty or whitespace.
- An attendee can only register for an active event with available capacity.
- Cancelled events cannot accept new registrations.
- Events are managed during the current application session.

## 11. Known Limitations

- Event information is stored in memory and is lost when the application closes.
- The application does not use a database.
- There is no user authentication or role management.
- The application is a console application and does not provide a graphical interface.
- The application does not support event dates, payments or notifications.

These limitations are outside the current assignment's basic requirements.

## 12. GitHub Repository

Repository:

https://github.com/tshegofatsomakgato17-gif/CommunityEventManagement

The repository contains the original implementation, refactored code, automated tests and project documentation.