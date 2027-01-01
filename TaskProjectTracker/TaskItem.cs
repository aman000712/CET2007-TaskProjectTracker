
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


/// <summary>
/// Represents the abstract base class for all tasks in the task tracker.
/// Provides common task properties and requires derived classes to implement
/// task summary and cloning functionality.
/// </summary>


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


    /// <summary>
    /// Initializes a task with the specified ID, title, due date,
    /// priority, assignee, and optional description.
    /// </summary>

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

    /// <summary>
    /// Returns a formatted summary of the task.
    /// </summary>
    public abstract string GetSummary();


    /// <summary>
    /// Creates and returns a copy of the current task.
    /// </summary>
    public abstract TaskItem Clone();
}
