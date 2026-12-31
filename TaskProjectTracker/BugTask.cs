
namespace TaskProjectTracker;

public class BugTask : TaskItem
{
    // 1. Property
    public string Severity { get; set; } = "Medium";

    // 2. Parameterless constructor
    public BugTask() { }

    // 3. Full constructor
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
    public override string GetSummary()
    {
        return $"[Bug] {FormatBase()} | Severity: {Severity}";
    }

    // 5. Override Clone()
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
