
namespace TaskProjectTracker;

/// <summary>
/// Represents a bug task with additional severity information.
/// Inherits common task properties and behaviour from TaskItem.
/// </summary>
public class BugTask : TaskItem
{
    // 1. Property
    public string Severity { get; set; } = "Medium";

    // 2. Parameterless constructor
    public BugTask() { }

    // 3. Full constructor

    /// <summary>
    /// Initializes a bug task with the specified details and severity.
    /// </summary>
    public BugTask(
        int id,
        string title,
        DateTime dueDate,
        TaskPriority priority,
        string assignee,
        string severity = "Medium",
        string description = "")
        : base(id, title, dueDate, priority, assignee, description)
    {
        Severity = severity;
    }

    // 4. Override GetSummary()

    /// <summary>
    /// Returns a formatted summary containing bug task details and severity.
    /// </summary>
    public override string GetSummary()
    {
        return $"[Bug] {FormatBase()} | Severity: {Severity}";
    }

    // 5. Override Clone()

    /// <summary>
    /// Creates and returns a copy of the bug task, including its severity.
    /// </summary>
    public override TaskItem Clone()
    {
        return new BugTask
        {
            Id = Id,
            Title = Title,
            Description = Description,
            DueDate = DueDate,
            Priority = Priority,
            Assignee = Assignee,
            Status = Status,
            Severity = Severity
        };
    }
}
