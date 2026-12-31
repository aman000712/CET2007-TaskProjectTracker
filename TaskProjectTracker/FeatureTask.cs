
namespace TaskProjectTracker;

public class FeatureTask : TaskItem
{
    // 1. Property
    public int EstimatedHours { get; set; }

    // 2. Parameterless constructor
    public FeatureTask() { }

    // 3. Full constructor
    public FeatureTask(
        int id,
        string title,
        DateTime dueDate,
        TaskPriority priority,
        string assignee,
        int estimatedHours = 1,
        string description = "")
        : base(id, title, dueDate, priority, assignee, description)
    {
        EstimatedHours = estimatedHours;
    }

    // 4. Override GetSummary()
    public override string GetSummary()
    {
        return $"[Feature] {FormatBase()} | Est: {EstimatedHours}h";
    }

    // 5. Override Clone()
    public override TaskItem Clone()
    {
        return new FeatureTask
        {
            Id = Id,
            Title = Title,
            Description = Description,
            DueDate = DueDate,
            Priority = Priority,
            Assignee = Assignee,
            Status = Status,
            EstimatedHours = EstimatedHours
        };
    }
}
