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
        File.AppendAllText(_filePath,
            $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}");
    }
}
