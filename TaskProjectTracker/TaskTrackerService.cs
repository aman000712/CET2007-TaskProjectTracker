namespace TaskProjectTracker;

public class TaskTrackerService
{
    private readonly ITaskRepository _repository;
    private readonly ActionLogger _logger;

    public TaskTrackerService(ITaskRepository repository, ActionLogger logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public TaskItem CreateTask(string title, DateTime dueDate,
        TaskPriority priority, string assignee, string description = "")
    {
        title = title?.Trim() ?? "";
        assignee = assignee?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Task title cannot be empty.", nameof(title));
        if (string.IsNullOrWhiteSpace(assignee))
            throw new ArgumentException("Assignee cannot be empty.", nameof(assignee));
        if (!Enum.IsDefined(priority))
            throw new ArgumentOutOfRangeException(nameof(priority));
        if (dueDate == default)
            throw new ArgumentException("A valid due date is required.", nameof(dueDate));

        int nextId = _repository.GetAll().Select(t => t.Id).DefaultIfEmpty(0).Max() + 1;
        var task = new TaskItem(nextId, title, dueDate, priority, assignee, description);
        _repository.Add(task);
        _logger.Log($"Created task {task.Id}: {task.Title}.");
        return task;
    }

    public TaskItem? FindById(int id) => _repository.GetById(id);

    public IReadOnlyList<TaskItem> SearchTasks(string searchTerm)
    {
        searchTerm = searchTerm?.Trim() ?? "";
        if (searchTerm.Length == 0) return _repository.GetAll();

        return _repository.GetAll()
            .Where(t => t.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                     || t.Description.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                     || t.Assignee.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
            .OrderBy(t => t.Id).ToList();
    }

    public void UpdateStatus(int taskId, TaskState newStatus)
    {
        if (!Enum.IsDefined(newStatus))
            throw new ArgumentOutOfRangeException(nameof(newStatus));

        TaskItem task = _repository.GetById(taskId)
            ?? throw new KeyNotFoundException("Task not found.");

        TaskState oldStatus = task.Status;
        task.Status = newStatus;
        _repository.Update(task);
        _logger.Log($"Task {task.Id} status changed from {oldStatus} to {newStatus}.");
    }

    public IReadOnlyList<TaskItem> SortByPriority() =>
        _repository.GetAll()
            .OrderByDescending(t => t.Priority)
            .ThenBy(t => t.DueDate).ToList();

    public IReadOnlyList<TaskItem> SortByDeadline() =>
        _repository.GetAll()
            .OrderBy(t => t.DueDate)
            .ThenByDescending(t => t.Priority).ToList();

    public string ExportTaskReport(string filePath, DateTime today, int upcomingWithinDays = 7)
    {
        if (upcomingWithinDays < 0)
            throw new ArgumentOutOfRangeException(nameof(upcomingWithinDays));

        DateTime currentDate = today.Date;
        DateTime upcomingLimit = currentDate.AddDays(upcomingWithinDays);

        List<TaskItem> overdue = _repository.GetAll()
            .Where(t => t.Status != TaskState.Done && t.DueDate.Date < currentDate)
            .OrderBy(t => t.DueDate).ToList();

        List<TaskItem> upcoming = _repository.GetAll()
            .Where(t => t.Status != TaskState.Done
                     && t.DueDate.Date >= currentDate
                     && t.DueDate.Date <= upcomingLimit)
            .OrderBy(t => t.DueDate).ToList();

        var lines = new List<string>
        {
            "TASK AND PROJECT TRACKER REPORT",
            $"Generated: {currentDate:yyyy-MM-dd}",
            "",
            $"OVERDUE TASKS ({overdue.Count})"
        };

        lines.AddRange(overdue.Select(FormatTask));
        lines.Add("");
        lines.Add($"UPCOMING TASKS - NEXT {upcomingWithinDays} DAYS ({upcoming.Count})");
        lines.AddRange(upcoming.Select(FormatTask));

        string report = string.Join(Environment.NewLine, lines);
        string? directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(directory))
            Directory.CreateDirectory(directory);
        File.WriteAllText(filePath, report);
        _logger.Log($"Exported task report to {filePath}.");
        return report;
    }

    public IReadOnlyList<TaskItem> GetAllTasks() =>
        _repository.GetAll().OrderBy(t => t.Id).ToList();

    private static string FormatTask(TaskItem task) =>
        $"ID: {task.Id} | {task.Title} | Due: {task.DueDate:yyyy-MM-dd} | " +
        $"Priority: {task.Priority} | Assignee: {task.Assignee} | Status: {task.Status}";
}
