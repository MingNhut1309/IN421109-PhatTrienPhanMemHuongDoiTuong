namespace EduHub.Ch02.Logging;

public class ConsoleLogger : IAppLogger
{
    public void Info(string message) => Console.WriteLine($"[INFO] {message}");

    public void Error(string message) => Console.WriteLine($"[ERROR] {message}");
}
