
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TaskProjectTracker;

public class JsonTaskRepository : ITaskRepository
{
    private readonly string _filePath;
    private readonly List<TaskItem> _tasks;

    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public JsonTaskRepository(string filePath)
    {
        _filePath = filePath;

        string? directory = Path.GetDirectoryName(_filePath);

        if (!string.IsNullOrWhiteSpace(directory))
            Directory.CreateDirectory(directory);

        if (File.Exists(_filePath))
        {
            string json = File.ReadAllText(_filePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                _tasks = new List<TaskItem>();
                Save();
            }
            else
            {
                try
                {
                    _tasks = JsonSerializer.Deserialize<List<TaskItem>>(
                        json, _options) ?? new List<TaskItem>();
                }
                catch (JsonException ex)
                {
                    throw new InvalidDataException(
                        $"Task data file '{_filePath}' contains invalid JSON and could not be loaded.",
                        ex);
                }
            }
        }
        else
        {
            _tasks = new List<TaskItem>();
            Save();
        }
    }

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
        Save();
    }

    public void Update(TaskItem task)
    {
        int index = _tasks.FindIndex(t => t.Id == task.Id);

        if (index < 0)
            throw new KeyNotFoundException("Task not found.");

        _tasks[index] = task.Clone();
        Save();
    }

    private void Save() =>
        File.WriteAllText(
            _filePath,
            JsonSerializer.Serialize(_tasks, _options));
}
