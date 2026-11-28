namespace EduHub.Ch02.Logging;

public class FileLogger : IAppLogger
{
    private readonly string _filePath;

    public FileLogger(string filePath = "club-log.txt")
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("Đường dẫn file log không hợp lệ.", nameof(filePath));
        _filePath = filePath;
    }

    public void Info(string message) => Append("INFO", message);

    public void Error(string message) => Append("ERROR", message);

    private void Append(string level, string message)
        => File.AppendAllText(_filePath, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}{Environment.NewLine}");
}
