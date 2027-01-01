
namespace TaskProjectTracker;

/// <summary>
/// Represents a feature development task with an estimated number of working hours.
/// Inherits common task properties and behaviour from TaskItem.
/// </summary>
public class FeatureTask : TaskItem
{
    // 1. Property
    public int EstimatedHours { get; set; }

    // 2. Parameterless constructor
    public FeatureTask() { }

    // 3. Full constructor

    /// <summary>
    /// Initializes a feature task with the specified details and estimated hours.
    /// </summary>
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

    /// <summary>
    /// Returns a formatted summary containing feature task details and estimated hours.
    /// </summary>
    public override string GetSummary()
    {
        return $"[Feature] {FormatBase()} | Est: {EstimatedHours}h";
    }

    // 5. Override Clone()

    /// <summary>
    /// Creates and returns a copy of the feature task, including its estimated hours.
    /// </summary>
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
