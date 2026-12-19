# Design Decisions and Refactoring Explanation

## 1. Introduction

The purpose of this project was to identify problems in a poorly designed application and improve its structure, maintainability, reliability and testability.

The original Community Event Management application was a console-based program where event data, user interaction and business logic were handled together.

The refactoring focused on improving the application's design without introducing unnecessary complexity.

## 2. Problems Identified

### 2.1 Use of Parallel Lists

The original application stored event information in separate lists:

- Event names.
- Event locations.
- Event capacities.
- Attendee counts.
- Event cancellation statuses.

This approach made the code difficult to maintain because related information was stored separately.

There was also a risk that the lists could become inconsistent if an item was added or removed incorrectly.

**Decision:** Replace the parallel lists with a dedicated Event class.

**Reason:** A single object groups related information together, making the application easier to understand and maintain.

### 2.2 Business Logic Mixed with Console Presentation

The original Program.cs file handled menu display, input collection, event creation, registration and cancellation.

This meant that presentation and business responsibilities were mixed together.

**Decision:** Introduce an EventService class and move event management operations into it.

**Reason:** Separating responsibilities makes the code easier to maintain, test and modify. Program.cs can focus on user interaction while EventService handles business operations.

### 2.3 Unsafe Numeric Input Conversion

The original application used Convert.ToInt32() to convert user input.

When a user entered invalid text such as "abc", the application threw an unhandled FormatException and stopped running.

**Decision:** Use int.TryParse() for numeric input.

**Reason:** TryParse allows the application to detect invalid input and display an appropriate message instead of crashing.

### 2.4 Missing Event Validation

The original application did not adequately validate event names, locations or capacities.

**Decision:** Add validation inside EventService.

The service now rejects:
- Empty event names.
- Empty event locations.
- Zero or negative event capacities.

**Reason:** Validation protects the application from accepting incomplete or invalid event information. Keeping these checks in the service also ensures they apply regardless of where the service is called.

## 3. Refactored Design

### 3.1 Event Model

The Event class represents an individual community event.

It contains:
- Id.
- Name.
- Location.
- Capacity.
- AttendeeCount.
- IsCancelled.

The class uses encapsulation by making important property setters private.

It also contains methods for attendee registration and event cancellation.

This ensures that event state is changed through controlled operations.

### 3.2 EventService

The EventService class manages the application's event operations.

Its responsibilities include:
- Adding events.
- Retrieving all events.
- Finding an event by ID.
- Registering attendees.
- Cancelling events.
- Validating event information.

This separates business rules from console interaction.

### 3.3 Program.cs

The Program.cs file is now responsible for:
- Displaying the application menu.
- Collecting user input.
- Displaying event information.
- Showing success and error messages.
- Calling the EventService methods.

It no longer contains the main event-management business rules.

## 4. Object-Oriented Programming Principles

### Encapsulation

The Event model protects its internal state through private property setters and controlled methods.

For example, attendee counts can only be increased through RegisterAttendee().

### Separation of Responsibilities

The application has separate responsibilities:

- Program.cs handles presentation.
- Event.cs represents event data and behaviour.
- EventService.cs handles event management operations.

This improves maintainability and makes the code easier to test.

## 5. Automated Testing

An xUnit test project was introduced to verify the behaviour of the application.

The tests cover:

- Successful event creation.
- Event name validation.
- Event location validation.
- Event capacity validation.
- Trimming unnecessary spaces.
- Retrieving events by ID.
- Handling unknown event IDs.
- Successful attendee registration.
- Rejecting invalid registrations.
- Preventing registration when capacity is full.
- Preventing registration after cancellation.
- Successful event cancellation.
- Preventing repeated cancellation.

The latest recorded test execution produced:

- 19 tests.
- 19 passed.
- 0 failed.
- 0 skipped.

Automated testing helps identify problems early and provides evidence that the refactored operations behave as expected.

## 6. Design Patterns Considered

The project uses a straightforward service-based structure.

Additional patterns such as Repository, Factory and Dependency Injection were not introduced.

**Reason:** The current application is small and stores information in memory. Introducing additional patterns would increase complexity without providing enough practical benefit for the current requirements.

The decision was to use the simplest structure that adequately addresses the identified problems.

## 7. Assumptions

The following assumptions were made:

1. Every newly created event receives a unique ID.
2. Event capacity must be greater than zero.
3. Event names and locations must contain valid text.
4. Events cannot accept registrations after cancellation.
5. Attendee registration cannot exceed event capacity.
6. Event information only needs to remain available while the application is running.

## 8. Known Limitations

The refactored application still has some limitations:

- Event data is stored in memory and is not saved permanently.
- There is no database integration.
- There is no authentication or user account management.
- There is no graphical user interface.
- Event dates, payments and notifications are not supported.

These features were not necessary for the current assignment scope.

## 9. Conclusion

The refactoring improved the structure and reliability of the Community Event Management application.

Parallel lists were replaced with a dedicated Event model, business operations were moved into EventService, input validation was improved and automated tests were introduced.

The result is a more maintainable and testable application with clearer separation of responsibilities.

The project demonstrates that effective refactoring should solve actual design problems rather than introduce unnecessary complexity.