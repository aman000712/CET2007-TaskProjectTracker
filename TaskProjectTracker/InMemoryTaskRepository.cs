
namespace TaskProjectTracker;

public class InMemoryTaskRepository : ITaskRepository
{
    private readonly List<TaskItem> _tasks = new();

    public IReadOnlyList<TaskItem> GetAll() =>
        _tasks.Select(t => t.Clone()).ToList();

    public TaskItem? GetById(int id) =>
        _tasks.Where(t => t.Id == id)
              .Select(t => t.Clone())
              .FirstOrDefault();

    public void Add(TaskItem task)
    {
        if (_tasks.Any(t => t.Id == task.Id))
            throw new InvalidOperationException("Task ID already exists.");

        _tasks.Add(task.Clone());
    }

    public void Update(TaskItem task)
    {
        int index = _tasks.FindIndex(t => t.Id == task.Id);

        if (index < 0)
            throw new KeyNotFoundException("Task not found.");

        _tasks[index] = task.Clone();
    }
}
