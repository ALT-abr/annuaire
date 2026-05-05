using System.IO;

namespace appWPF.Services;

public class LogService
{
    private readonly string _logFilePath;

    public LogService()
    {
        var logDirectory = Path.Combine(AppContext.BaseDirectory, "Logs");
        Directory.CreateDirectory(logDirectory);
        _logFilePath = Path.Combine(logDirectory, "application.log");
    }

    public void Write(string message)
    {
        var logLine = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}";
        System.Diagnostics.Debug.WriteLine(logLine);
        File.AppendAllText(_logFilePath, logLine + Environment.NewLine);
    }
}
