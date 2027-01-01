# Task & Project Tracker

A .NET 8 C# console application based on Scenario 3: Task & Project Tracker.

## Features

- Create tasks with automatically generated unique integer IDs.
- Store title, description, due date, priority, assignee and status.
- Task statuses: `ToDo`, `InProgress` and `Done`.
- Update task status.
- Search by task title, description or assignee using Linear Search.
- Search tasks by ID using Binary Search.
- Sort tasks by priority or deadline using LINQ.
- Sort tasks by priority or deadline using Bubble Sort.
- Support different task types through inheritance:
  - `BugTask` – includes bug severity.
  - `FeatureTask` – includes estimated development hours.
- Save and load tasks using JSON file persistence.
- Support polymorphic JSON serialization and deserialization.
- Validate dates using the exact `yyyy-MM-dd` format.
- Handle missing, empty and corrupted JSON files.
- Export a text report containing overdue and upcoming tasks.
- Log task creation, status updates and report exports.
- Handle application startup and runtime exceptions.

## Application Menu

| Option | Function |
|---|---|
| 1 | Create a task |
| 2 | Update task status |
| 3 | Search tasks (Linear Search) |
| 4 | Show all tasks |
| 5 | Sort by priority (LINQ) |
| 6 | Sort by deadline (LINQ) |
| 7 | Export overdue/upcoming report |
| 8 | Search task by ID (Binary Search) |
| 9 | Sort by priority (Bubble Sort) |
| 10 | Sort by deadline (Bubble Sort) |
| 0 | Exit application |

## Solution Structure

- `TaskProjectTracker`: Console application and business logic.
- `TaskProjectTracker.Tests`: MSTest unit tests and integration tests.

## Design Choices & Patterns

### 1. Repository Pattern

The application uses the Repository Pattern to separate data access from business logic.

- `ITaskRepository`: Defines the repository contract.
- `InMemoryTaskRepository`: Stores tasks in memory for testing.
- `JsonTaskRepository`: Stores and retrieves tasks using a JSON file.

This makes the application easier to maintain and allows different storage implementations without changing the business logic.

### 2. Dependency Injection (DI)

Dependencies are passed into `TaskTrackerService` through its constructor.

For example:
- `ITaskRepository`
- `ActionLogger`

This reduces tight coupling and makes unit testing easier by allowing mock or in-memory dependencies.

### 3. Inheritance and Polymorphism

The application uses an abstract base class called `TaskItem`.

Two concrete classes inherit from it:

- `BugTask`
- `FeatureTask`

Both implement their own `GetSummary()` and `Clone()` methods.

Polymorphism allows the application to handle different task types through the common `TaskItem` type.

JSON polymorphism preserves the actual task type when saving and loading records.

### 4. Searching Algorithms

**Linear Search – O(n)**

- Checks tasks one by one.
- Used to search by title, description or assignee.
- Works without sorting the collection first.

**Binary Search – O(log n)**

- Searches for a task using its ID.
- Requires sorted data.
- The binary-search loop is O(log n). The current implementation sorts the collection first using LINQ, so the complete method takes O(n log n).

### 5. Sorting Algorithms

**Bubble Sort – O(n²)**

- Compares adjacent elements and swaps them when necessary.
- Implemented manually to demonstrate sorting algorithm logic.
- Includes an early-exit optimization when no swaps occur.

**LINQ Sorting – O(n log n)**

- Uses `OrderBy()` to sort tasks.
- Provides a simpler and more readable approach to sorting collections.

Both approaches are implemented to demonstrate the difference between manual and built-in sorting techniques.

## Open in Visual Studio

1. Extract the project ZIP.
2. Open `TaskProjectTracker.sln`.
3. Wait for NuGet package restore.
4. Select **Build > Build Solution**.
5. Set `TaskProjectTracker` as the startup project.
6. Press **Ctrl + F5** to run the console program.
7. Open **Test > Test Explorer** and select **Run All**.

## Terminal Commands

Run from the solution folder:

```bash
dotnet restore
dotnet build
dotnet run --project TaskProjectTracker
dotnet test
```

## Unit Testing

Unit tests use `InMemoryTaskRepository` to isolate the service and business logic.

They cover:

- Task creation and ID generation.
- Title and assignee validation.
- Status updates and unknown IDs.
- Searching by title, description and assignee.
- Sorting by priority and deadline.
- BugTask and FeatureTask creation.
- Binary search by ID.
- Bubble Sort results compared with LINQ sorting.
- Overdue/upcoming report content and completed-task exclusion.

## Integration Testing

Integration tests use the real JSON repository and file system in temporary folders.

They cover:

- Task creation and status persistence after reopening the repository.
- Action logging for task creation and status updates.
- Automatic creation of a missing JSON file.
- Exporting and reading a report generated from persisted tasks.
- Polymorphic task persistence.
- Handling empty or whitespace-only JSON files.
- Handling corrupted JSON files using `InvalidDataException`.

The tests clean up their temporary files and do not modify the application's actual Data folder.

## Error Handling and Validation

- Task titles and assignees are validated.
- Dates must follow the exact `yyyy-MM-dd` format.
- Invalid task data is rejected.
- Missing JSON files are created automatically.
- Empty JSON files are treated as empty task collections.
- Corrupted JSON data is handled with an `InvalidDataException`.
- Startup and runtime exceptions are handled to prevent unexpected application crashes.

## XML Documentation

Main classes, interfaces, constructors and public methods include XML summary comments (`/// <summary>`) to improve code readability and maintainability.

## Application Data

When the application runs, it creates a `Data` folder beside its executable containing:

- `tasks.json` – Saved task records.
- `activity.log` – Important action history.
- `task-report.txt` – Exported overdue/upcoming report.

## Technologies Used

- C#
- .NET 8
- Object-Oriented Programming (OOP)
- JSON Serialization and Deserialization
- LINQ
- MSTest
- File Handling
- Git and GitHub