
namespace TaskProjectTracker;

/// <summary>
/// Implements the task repository using an in-memory collection.
/// Stores and manages task objects during application execution.
/// </summary>
public class InMemoryTaskRepository : ITaskRepository
{
    private readonly List<TaskItem> _tasks = new();

    /// <summary>
    /// Retrieves all stored tasks as independent copies.
    /// </summary>
    public IReadOnlyList<TaskItem> GetAll() =>
        _tasks.Select(t => t.Clone()).ToList();

    /// <summary>
    /// Finds and returns a copy of a task using its ID.
    /// Returns null if the task does not exist.
    /// </summary>
    public TaskItem? GetById(int id) =>
        _tasks.Where(t => t.Id == id)
              .Select(t => t.Clone())
              .FirstOrDefault();

    /// <summary>
    /// Adds a copy of a new task to the in-memory collection.
    /// Throws an exception if the task ID already exists.
    /// </summary>
    public void Add(TaskItem task)
    {
        if (_tasks.Any(t => t.Id == task.Id))
            throw new InvalidOperationException("Task ID already exists.");

        _tasks.Add(task.Clone());
    }

    /// <summary>
    /// Updates an existing task using its unique identifier.
    /// Throws an exception if the task does not exist.
    /// </summary>
    public void Update(TaskItem task)
    {
        int index = _tasks.FindIndex(t => t.Id == task.Id);

        if (index < 0)
            throw new KeyNotFoundException("Task not found.");

        _tasks[index] = task.Clone();
    }
}
