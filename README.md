# Task & Project Tracker

A .NET 8 C# console application based on Scenario 3: Task & Project Tracker.

## Features
- Create tasks with automatically generated unique integer IDs.
- Store title, description, due date, priority, assignee and status.
- Task statuses: ToDo, InProgress and Done.
- Update task status.
- Search by task title, description or assignee.
- Sort tasks by priority or deadline.
- Save and load tasks using a JSON file.
- Export a text report containing overdue and upcoming tasks.
- Log task creation, status updates and report exports.

## Solution structure
- `TaskProjectTracker`: console application and business logic.
- `TaskProjectTracker.Tests`: MSTest unit tests and integration tests.

## Open in Visual Studio
1. Extract the ZIP.
2. Open `TaskProjectTracker.sln`.
3. Wait for NuGet package restore.
4. Select **Build > Build Solution**.
5. Set `TaskProjectTracker` as the startup project.
6. Press **Ctrl+F5** to run the console program.
7. Open **Test > Test Explorer** and select **Run All**.

## Terminal commands
Run from the solution folder:

```bash
dotnet restore
dotnet build
dotnet run --project TaskProjectTracker
dotnet test
```

## Unit testing
Unit tests use `InMemoryTaskRepository` to isolate the service/business logic. They cover:
- task creation and ID generation
- title and assignee validation
- status updates and unknown IDs
- searching title, description and assignee
- sorting by priority and deadline
- overdue/upcoming report content and completed-task exclusion

## Integration testing
Integration tests use the real JSON repository and file system in temporary folders. They cover:
- task creation and status persistence after reopening the repository
- action logging for task creation and status updates
- automatic creation of a missing JSON file
- exporting and reading a report generated from persisted tasks

The tests clean up their temporary files and do not modify the application's actual Data folder.

## Application data
When the application runs, it creates a `Data` folder beside its executable containing:
- `tasks.json` - saved task records
- `activity.log` - important action history
- `task-report.txt` - exported overdue/upcoming report
