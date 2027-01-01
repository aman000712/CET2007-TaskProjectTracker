
namespace TaskProjectTracker;

/// <summary>
/// Records application activities and actions in a log file
/// with timestamps for tracking and debugging purposes.
/// </summary>
public class ActionLogger
{
    private readonly string _filePath;

    /// <summary>
    /// Initializes the logger with the specified file path.
    /// Creates the parent directory if it does not exist.
    /// </summary>
    public ActionLogger(string filePath)
    {
        _filePath = filePath;

        string? directory = Path.GetDirectoryName(_filePath);

        if (!string.IsNullOrWhiteSpace(directory))
            Directory.CreateDirectory(directory);
    }

    /// <summary>
    /// Writes a timestamped action message to the log file.
    /// </summary>
    public void Log(string message)
    {
        // Skip blank or whitespace-only log messages
        if (string.IsNullOrWhiteSpace(message))
            return;

        File.AppendAllText(
            _filePath,
            $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}");
    }
}
