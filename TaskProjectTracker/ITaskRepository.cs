
namespace TaskProjectTracker;

/// <summary>
/// Defines the contract for task data storage operations,
/// including retrieving, adding, and updating tasks.
/// </summary>
public interface ITaskRepository
{
    /// <summary>
    /// Retrieves all tasks from the repository.
    /// </summary>
    IReadOnlyList<TaskItem> GetAll();

    /// <summary>
    /// Retrieves a task using its unique identifier.
    /// Returns null if the task does not exist.
    /// </summary>
    TaskItem? GetById(int id);

    /// <summary>
    /// Adds a new task to the repository.
    /// </summary>
    void Add(TaskItem task);

    /// <summary>
    /// Updates an existing task in the repository.
    /// </summary>
    void Update(TaskItem task);
}
