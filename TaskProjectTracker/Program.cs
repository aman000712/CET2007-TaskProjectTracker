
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
            Console.WriteLine("0. Exit");
            Console.Write("Choose: ");

            try
            {
                switch (Console.ReadLine())
                {
                    case "1":
                        Console.Write("Task title: ");
                        string title = Console.ReadLine() ?? "";

                        Console.Write("Description: ");
                        string description = Console.ReadLine() ?? "";

                        Console.Write("Due date (yyyy-MM-dd): ");
                        DateTime dueDate = DateTime.Parse(Console.ReadLine() ?? "");

                        Console.WriteLine("Priority: 1=Low, 2=Medium, 3=High, 4=Critical");
                        Console.Write("Choose priority: ");
                        TaskPriority priority = (TaskPriority)int.Parse(Console.ReadLine() ?? "");

                        Console.Write("Assignee: ");
                        string assignee = Console.ReadLine() ?? "";

                        TaskItem created = service.CreateTask(
                            title, dueDate, priority, assignee, description);

                        Console.WriteLine($"Task created successfully. ID: {created.Id}");
                        break;

                    case "2":
                        Console.Write("Task ID: ");
                        int taskId = int.Parse(Console.ReadLine() ?? "");

                        Console.WriteLine("Status: 0=ToDo, 1=InProgress, 2=Done");
                        Console.Write("Choose status: ");
                        TaskState status = (TaskState)int.Parse(Console.ReadLine() ?? "");

                        service.UpdateStatus(taskId, status);
                        Console.WriteLine("Task status updated.");
                        break;

                    case "3":
                        Console.Write("Search title, description or assignee: ");
                        PrintTasks(service.SearchTasks(Console.ReadLine() ?? ""));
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
                        string reportPath = Path.Combine(dataFolder, "task-report.txt");
                        service.ExportTaskReport(reportPath, DateTime.Today);
                        Console.WriteLine($"Report exported to: {reportPath}");
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid menu option.");
                        break;
                }
            }
            // 3. Menu operation exception handling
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
            Console.WriteLine(
                $"ID: {task.Id} | {task.Title} | Due: {task.DueDate:yyyy-MM-dd} | " +
                $"Priority: {task.Priority} | Assignee: {task.Assignee} | Status: {task.Status}");
        }
    }
}
