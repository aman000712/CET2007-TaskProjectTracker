
using System.Globalization;

namespace TaskProjectTracker;

internal class Program
{
    private static void Main()
    {
        string dataFolder = Path.Combine(AppContext.BaseDirectory, "Data");

        TaskTrackerService service;

        // 1. Startup exception handling
        try
        {
            var repository = new JsonTaskRepository(
                Path.Combine(dataFolder, "tasks.json"));

            var logger = new ActionLogger(
                Path.Combine(dataFolder, "activity.log"));

            service = new TaskTrackerService(repository, logger);
        }
        catch (Exception ex) when (
            ex is InvalidDataException
            or System.Text.Json.JsonException
            or IOException
            or UnauthorizedAccessException)
        {
            Console.WriteLine($"Startup error: {ex.Message}");
            return;
        }

        // 2. Main application loop
        while (true)
        {
            Console.WriteLine("\n=== TASK & PROJECT TRACKER ===");
            Console.WriteLine("1. Create task");
            Console.WriteLine("2. Update task status");
            Console.WriteLine("3. Search tasks");
            Console.WriteLine("4. Show all tasks");
            Console.WriteLine("5. Sort by priority");
            Console.WriteLine("6. Sort by deadline");
            Console.WriteLine("7. Export overdue/upcoming report");
            Console.WriteLine("8. Search task by ID (Binary Search)");
            Console.WriteLine("9. Sort by priority (Bubble Sort)");
            Console.WriteLine("10. Sort by deadline (Bubble Sort)");
            Console.WriteLine("0. Exit");
            Console.Write("Choose: ");

            try
            {
                switch (Console.ReadLine())
                {
                    case "1":
                        string title = ReadRequiredString("Task title: ");

                        Console.Write("Description: ");
                        string description = Console.ReadLine() ?? "";

                        DateTime dueDate = ReadExactDate(
                            "Due date (yyyy-MM-dd): ");

                        Console.WriteLine(
                            "Priority: 1=Low, 2=Medium, 3=High, 4=Critical");

                        TaskPriority priority = (TaskPriority)ReadIntInRange(
                            "Choose priority (1-4): ", 1, 4);

                        string assignee = ReadRequiredString("Assignee: ");

                        // Select task type
                        Console.WriteLine("Task type: 1=Bug, 2=Feature");

                        int taskType = ReadIntInRange(
                            "Choose task type (1-2): ", 1, 2);

                        TaskItem created;

                        if (taskType == 1)
                        {
                            string severity = ReadRequiredString(
                                "Severity (Low/Medium/High/Critical): ");

                            created = service.CreateBugTask(
                                title, dueDate, priority,
                                assignee, severity, description);
                        }
                        else
                        {
                            int estimatedHours = ReadIntInRange(
                                "Estimated hours: ", 1, 1000);

                            created = service.CreateFeatureTask(
                                title, dueDate, priority,
                                assignee, estimatedHours, description);
                        }

                        Console.WriteLine(
                            $"Task created successfully. ID: {created.Id}");
                        break;

                    case "2":
                        int taskId = ReadIntInRange(
                            "Task ID: ", 1, int.MaxValue);

                        Console.WriteLine(
                            "Status: 0=ToDo, 1=InProgress, 2=Done");

                        TaskState status = (TaskState)ReadIntInRange(
                            "Choose status (0-2): ", 0, 2);

                        service.UpdateStatus(taskId, status);

                        Console.WriteLine("Task status updated.");
                        break;

                    case "3":
                        Console.Write(
                            "Search title, description or assignee: ");

                        PrintTasks(
                            service.SearchTasks(Console.ReadLine() ?? ""));
                        break;

                    case "4":
                        PrintTasks(service.GetAllTasks());
                        break;

                    case "5":
                        PrintTasks(service.SortByPriority());
                        break;

                    case "6":
                        PrintTasks(service.SortByDeadline());
                        break;

                    case "7":
                        string reportPath = Path.Combine(
                            dataFolder, "task-report.txt");

                        service.ExportTaskReport(
                            reportPath, DateTime.Today);

                        Console.WriteLine(
                            $"Report exported to: {reportPath}");
                        break;

                    // Binary Search by ID
                    case "8":
                        int searchId = ReadIntInRange(
                            "Task ID: ", 1, int.MaxValue);

                        TaskItem? found = service.BinarySearchById(searchId);

                        if (found != null)
                        {
                            Console.WriteLine(found.GetSummary());
                        }
                        else
                        {
                            Console.WriteLine("Task not found.");
                        }
                        break;

                    // Bubble Sort by Priority
                    case "9":
                        PrintTasks(service.SortByPriorityBubbleSort());
                        break;

                    // Bubble Sort by Deadline
                    case "10":
                        PrintTasks(service.SortByDeadlineBubbleSort());
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid menu option.");
                        break;
                }
            }
            catch (Exception ex) when (
                ex is ArgumentException
                or InvalidOperationException
                or KeyNotFoundException
                or FormatException
                or IOException
                or InvalidDataException
                or System.Text.Json.JsonException
                or UnauthorizedAccessException
                or OverflowException)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

    // Display all tasks using polymorphism
    private static void PrintTasks(IEnumerable<TaskItem> tasks)
    {
        List<TaskItem> items = tasks.ToList();

        if (items.Count == 0)
        {
            Console.WriteLine("No tasks found.");
            return;
        }

        foreach (TaskItem task in items)
        {
            Console.WriteLine(task.GetSummary());
        }
    }

    // 3. Read a required string
    private static string ReadRequiredString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            string input = Console.ReadLine()?.Trim() ?? "";

            if (!string.IsNullOrWhiteSpace(input))
            {
                return input;
            }

            Console.WriteLine(
                "Value cannot be empty. Please try again.");
        }
    }

    // 4. Read and validate an exact date
    private static DateTime ReadExactDate(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            string input = Console.ReadLine() ?? "";

            if (DateTime.TryParseExact(
                input,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime date))
            {
                return date;
            }

            Console.WriteLine(
                "Invalid date. Please use yyyy-MM-dd (e.g., 2026-12-31).");
        }
    }

    // 5. Read and validate an integer within a range
    private static int ReadIntInRange(
        string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);

            string input = Console.ReadLine() ?? "";

            if (int.TryParse(input, out int value)
                && value >= min
                && value <= max)
            {
                return value;
            }

            Console.WriteLine(
                $"Please enter a whole number between {min} and {max}.");
        }
    }
}
