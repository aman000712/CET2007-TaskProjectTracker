
using System.Text.Json.Serialization;

namespace TaskProjectTracker;

public enum TaskPriority
{
    Low = 1,
    Medium = 2,
    High = 3,
    Critical = 4
}

public enum TaskState
{
    ToDo,
    InProgress,
    Done
}

[JsonPolymorphic(TypeDiscriminatorPropertyName = "taskType")]
[JsonDerivedType(typeof(BugTask), "bug")]
[JsonDerivedType(typeof(FeatureTask), "feature")]
public abstract class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public DateTime DueDate { get; set; }
    public TaskPriority Priority { get; set; }
    public string Assignee { get; set; } = "";
    public TaskState Status { get; set; } = TaskState.ToDo;

    // Protected constructors
    protected TaskItem() { }

    protected TaskItem(
        int id,
        string title,
        DateTime dueDate,
        TaskPriority priority,
        string assignee,
        string description = "")
    {
        Id = id;
        Title = title;
        DueDate = dueDate.Date;
        Priority = priority;
        Assignee = assignee;
        Description = description;
        Status = TaskState.ToDo;
    }

    // Shared formatting for child classes
    protected string FormatBase()
    {
        return $"ID: {Id} | {Title} | Due: {DueDate:yyyy-MM-dd} | " +
               $"Priority: {Priority} | Assignee: {Assignee} | Status: {Status}";
    }

    // Abstract methods
    public abstract string GetSummary();

    public abstract TaskItem Clone();
}
