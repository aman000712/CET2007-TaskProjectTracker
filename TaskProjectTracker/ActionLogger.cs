
namespace TaskProjectTracker;

public class ActionLogger
{
    private readonly string _filePath;

    public ActionLogger(string filePath)
    {
        _filePath = filePath;

        string? directory = Path.GetDirectoryName(_filePath);

        if (!string.IsNullOrWhiteSpace(directory))
            Directory.CreateDirectory(directory);
    }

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
