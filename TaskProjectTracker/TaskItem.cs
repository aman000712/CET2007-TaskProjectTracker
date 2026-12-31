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

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public DateTime DueDate { get; set; }
    public TaskPriority Priority { get; set; }
    public string Assignee { get; set; } = "";
    public TaskState Status { get; set; } = TaskState.ToDo;

    public TaskItem() { }

    public TaskItem(int id, string title, DateTime dueDate,
        TaskPriority priority, string assignee, string description = "")
    {
        Id = id;
        Title = title;
        DueDate = dueDate.Date;
        Priority = priority;
        Assignee = assignee;
        Description = description;
        Status = TaskState.ToDo;
    }
}
