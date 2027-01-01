
namespace TaskProjectTracker;

/// <summary>
/// Provides the main business logic for task management,
/// including task creation, searching, sorting, status updates,
/// and report generation.
/// </summary>
public class TaskTrackerService
{
    private readonly ITaskRepository _repository;
    private readonly ActionLogger _logger;

    /// <summary>
    /// Initializes the task tracker service with a repository and logger.
    /// </summary>
    public TaskTrackerService(
        ITaskRepository repository,
        ActionLogger logger)
    {
        _repository = repository;
        _logger = logger;
    }

    // Shared validation helper
    private static void ValidateTask(
        string title,
        DateTime dueDate,
        TaskPriority priority,
        string assignee)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException(
                "Task title cannot be empty.", nameof(title));

        if (string.IsNullOrWhiteSpace(assignee))
            throw new ArgumentException(
                "Assignee cannot be empty.", nameof(assignee));

        if (!Enum.IsDefined(priority))
            throw new ArgumentOutOfRangeException(nameof(priority));

        if (dueDate == default)
            throw new ArgumentException(
                "A valid due date is required.", nameof(dueDate));
    }

    // Create Bug Task

    /// <summary>
    /// Creates a new bug task with the specified details and severity.
    /// </summary>
    public TaskItem CreateBugTask(
        string title,
        DateTime dueDate,
        TaskPriority priority,
        string assignee,
        string severity = "Medium",
        string description = "")
    {
        title = title?.Trim() ?? "";
        assignee = assignee?.Trim() ?? "";
        severity = severity?.Trim() ?? "";

        ValidateTask(title, dueDate, priority, assignee);

        if (string.IsNullOrWhiteSpace(severity))
            throw new ArgumentException(
                "Severity cannot be empty.", nameof(severity));

        int nextId = _repository.GetAll()
            .Select(t => t.Id)
            .DefaultIfEmpty(0)
            .Max() + 1;

        var task = new BugTask(
            nextId, title, dueDate, priority,
            assignee, severity, description);

        _repository.Add(task);

        _logger.Log(
            $"Created task {task.Id} (Bug): {task.Title}.");

        return task;
    }

    // Create Feature Task

    /// <summary>
    /// Creates a new feature task with the specified estimated hours.
    /// </summary>
    public TaskItem CreateFeatureTask(
        string title,
        DateTime dueDate,
        TaskPriority priority,
        string assignee,
        int estimatedHours = 1,
        string description = "")
    {
        title = title?.Trim() ?? "";
        assignee = assignee?.Trim() ?? "";

        ValidateTask(title, dueDate, priority, assignee);

        if (estimatedHours <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(estimatedHours),
                "Estimated hours must be greater than zero.");

        int nextId = _repository.GetAll()
            .Select(t => t.Id)
            .DefaultIfEmpty(0)
            .Max() + 1;

        var task = new FeatureTask(
            nextId, title, dueDate, priority,
            assignee, estimatedHours, description);

        _repository.Add(task);

        _logger.Log(
            $"Created task {task.Id} (Feature): {task.Title}.");

        return task;
    }

    // Keep old CreateTask for backward compatibility

    /// <summary>
    /// Creates a feature task with the default estimated duration of one hour.
    /// Maintains backward compatibility with the original task creation method.
    /// </summary>
    public TaskItem CreateTask(
        string title,
        DateTime dueDate,
        TaskPriority priority,
        string assignee,
        string description = "")
    {
        return CreateFeatureTask(
            title,
            dueDate,
            priority,
            assignee,
            1,
            description);
    }

    // Find task by ID (repository search)

    /// <summary>
    /// Finds a task using its unique identifier.
    /// Returns null if the task does not exist.
    /// </summary>
    public TaskItem? FindById(int id) =>
        _repository.GetById(id);

    // Manual Linear Search

    /// <summary>
    /// Searches tasks by title, description, or assignee using linear search.
    /// The search is case-insensitive.
    /// </summary>
    public IReadOnlyList<TaskItem> SearchTasks(string searchTerm)
    {
        searchTerm = searchTerm?.Trim() ?? "";

        if (searchTerm.Length == 0)
            return _repository.GetAll();

        var results = new List<TaskItem>();

        foreach (TaskItem task in _repository.GetAll())
        {
            if (task.Title.Contains(
                    searchTerm, StringComparison.OrdinalIgnoreCase)
                || task.Description.Contains(
                    searchTerm, StringComparison.OrdinalIgnoreCase)
                || task.Assignee.Contains(
                    searchTerm, StringComparison.OrdinalIgnoreCase))
            {
                results.Add(task);
            }
        }

        return results.OrderBy(t => t.Id).ToList();
    }

    // Manual Binary Search by ID

    /// <summary>
    /// Finds a task by ID using binary search on an ID-sorted collection.
    /// Returns null if the task does not exist.
    /// </summary>
    public TaskItem? BinarySearchById(int id)
    {
        List<TaskItem> sorted = _repository.GetAll()
            .OrderBy(t => t.Id)
            .ToList();

        int left = 0;
        int right = sorted.Count - 1;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;

            if (sorted[mid].Id == id)
                return sorted[mid];

            if (sorted[mid].Id < id)
                left = mid + 1;
            else
                right = mid - 1;
        }

        return null;
    }

    // Update task status

    /// <summary>
    /// Updates the status of an existing task and records the change.
    /// </summary>
    public void UpdateStatus(int taskId, TaskState newStatus)
    {
        if (!Enum.IsDefined(newStatus))
            throw new ArgumentOutOfRangeException(nameof(newStatus));

        TaskItem task = _repository.GetById(taskId)
            ?? throw new KeyNotFoundException("Task not found.");

        TaskState oldStatus = task.Status;

        task.Status = newStatus;

        _repository.Update(task);

        _logger.Log(
            $"Task {task.Id} status changed from {oldStatus} to {newStatus}.");
    }

    // Sort by priority using LINQ

    /// <summary>
    /// Returns tasks sorted by priority in descending order using LINQ.
    /// Uses due date as a secondary sorting criterion.
    /// </summary>
    public IReadOnlyList<TaskItem> SortByPriority() =>
        _repository.GetAll()
            .OrderByDescending(t => t.Priority)
            .ThenBy(t => t.DueDate)
            .ToList();

    // Sort by deadline using LINQ

    /// <summary>
    /// Returns tasks sorted by due date in ascending order using LINQ.
    /// Uses priority as a secondary sorting criterion.
    /// </summary>
    public IReadOnlyList<TaskItem> SortByDeadline() =>
        _repository.GetAll()
            .OrderBy(t => t.DueDate)
            .ThenByDescending(t => t.Priority)
            .ToList();

    // Manual Bubble Sort by Priority

    /// <summary>
    /// Sorts tasks by priority using the Bubble Sort algorithm.
    /// Uses due date as a secondary sorting criterion.
    /// </summary>
    public IReadOnlyList<TaskItem> SortByPriorityBubbleSort()
    {
        List<TaskItem> tasks = _repository.GetAll().ToList();

        for (int i = 0; i < tasks.Count - 1; i++)
        {
            bool swapped = false;

            for (int j = 0; j < tasks.Count - i - 1; j++)
            {
                if (tasks[j].Priority < tasks[j + 1].Priority
                    || (tasks[j].Priority == tasks[j + 1].Priority
                        && tasks[j].DueDate > tasks[j + 1].DueDate))
                {
                    (tasks[j], tasks[j + 1]) =
                        (tasks[j + 1], tasks[j]);

                    swapped = true;
                }
            }

            if (!swapped)
                break;
        }

        return tasks;
    }

    // Manual Bubble Sort by Deadline

    /// <summary>
    /// Sorts tasks by due date using the Bubble Sort algorithm.
    /// Uses priority as a secondary sorting criterion.
    /// </summary>
    public IReadOnlyList<TaskItem> SortByDeadlineBubbleSort()
    {
        List<TaskItem> tasks = _repository.GetAll().ToList();

        for (int i = 0; i < tasks.Count - 1; i++)
        {
            bool swapped = false;

            for (int j = 0; j < tasks.Count - i - 1; j++)
            {
                if (tasks[j].DueDate > tasks[j + 1].DueDate
                    || (tasks[j].DueDate == tasks[j + 1].DueDate
                        && tasks[j].Priority < tasks[j + 1].Priority))
                {
                    (tasks[j], tasks[j + 1]) =
                        (tasks[j + 1], tasks[j]);

                    swapped = true;
                }
            }

            if (!swapped)
                break;
        }

        return tasks;
    }

    // Export task report

    /// <summary>
    /// Exports overdue and upcoming tasks to a report file.
    /// Excludes completed tasks from both report sections.
    /// </summary>
    public string ExportTaskReport(
        string filePath,
        DateTime today,
        int upcomingWithinDays = 7)
    {
        if (upcomingWithinDays < 0)
            throw new ArgumentOutOfRangeException(
                nameof(upcomingWithinDays));

        DateTime currentDate = today.Date;
        DateTime upcomingLimit =
            currentDate.AddDays(upcomingWithinDays);

        IReadOnlyList<TaskItem> allTasks = _repository.GetAll();

        List<TaskItem> overdue = allTasks
            .Where(t =>
                t.Status != TaskState.Done
                && t.DueDate.Date < currentDate)
            .OrderBy(t => t.DueDate)
            .ToList();

        List<TaskItem> upcoming = allTasks
            .Where(t =>
                t.Status != TaskState.Done
                && t.DueDate.Date >= currentDate
                && t.DueDate.Date <= upcomingLimit)
            .OrderBy(t => t.DueDate)
            .ToList();

        var lines = new List<string>
        {
            "TASK AND PROJECT TRACKER REPORT",
            $"Generated: {currentDate:yyyy-MM-dd}",
            "",
            $"OVERDUE TASKS ({overdue.Count})"
        };

        lines.AddRange(overdue.Select(t => t.GetSummary()));

        lines.Add("");

        lines.Add(
            $"UPCOMING TASKS - NEXT {upcomingWithinDays} DAYS ({upcoming.Count})");

        lines.AddRange(upcoming.Select(t => t.GetSummary()));

        string report = string.Join(
            Environment.NewLine, lines);

        string? directory = Path.GetDirectoryName(filePath);

        if (!string.IsNullOrWhiteSpace(directory))
            Directory.CreateDirectory(directory);

        File.WriteAllText(filePath, report);

        _logger.Log(
            $"Exported task report to {filePath}.");

        return report;
    }

    // Get all tasks

    /// <summary>
    /// Retrieves all tasks from the repository ordered by ID.
    /// </summary>
    public IReadOnlyList<TaskItem> GetAllTasks() =>
        _repository.GetAll()
            .OrderBy(t => t.Id)
            .ToList();
}
