
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TaskProjectTracker;

/// <summary>
/// Implements the task repository using JSON file storage.
/// Handles loading, saving, and managing tasks with persistent storage.
/// </summary>
public class JsonTaskRepository : ITaskRepository
{
    private readonly string _filePath;
    private readonly List<TaskItem> _tasks;

    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    /// <summary>
    /// Initializes the JSON repository using the specified file path.
    /// Loads existing tasks or creates a new empty JSON file.
    /// </summary>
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
    /// Adds a new task to the repository and saves it to the JSON file.
    /// </summary>
    public void Add(TaskItem task)
    {
        if (_tasks.Any(t => t.Id == task.Id))
            throw new InvalidOperationException("Task ID already exists.");

        _tasks.Add(task.Clone());
        Save();
    }

    /// <summary>
    /// Updates an existing task and saves the changes to the JSON file.
    /// </summary>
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
