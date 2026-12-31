namespace TaskProjectTracker;

public class InMemoryTaskRepository : ITaskRepository
{
    private readonly List<TaskItem> _tasks = new();

    public IReadOnlyList<TaskItem> GetAll() => _tasks.Select(Clone).ToList();

    public TaskItem? GetById(int id) =>
        _tasks.Where(t => t.Id == id).Select(Clone).FirstOrDefault();

    public void Add(TaskItem task)
    {
        if (_tasks.Any(t => t.Id == task.Id))
            throw new InvalidOperationException("Task ID already exists.");
        _tasks.Add(Clone(task));
    }

    public void Update(TaskItem task)
    {
        int index = _tasks.FindIndex(t => t.Id == task.Id);
        if (index < 0) throw new KeyNotFoundException("Task not found.");
        _tasks[index] = Clone(task);
    }

    private static TaskItem Clone(TaskItem task) => new()
    {
        Id = task.Id,
        Title = task.Title,
        Description = task.Description,
        DueDate = task.DueDate,
        Priority = task.Priority,
        Assignee = task.Assignee,
        Status = task.Status
    };
}
