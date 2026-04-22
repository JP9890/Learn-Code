using System;
using System.IO;
using System.Text;
using CleanCodeAssignments.Comprehensive.Interfaces;

namespace CleanCodeAssignments.Comprehensive.Services;

public class FileLoggerService : ILoggerService
{
    private readonly StringBuilder _logBuffer = new StringBuilder();

    public void LogInfo(string message)
    {
        Log("INFO", message);
    }

    public void LogError(string message)
    {
        Log("ERROR", message);
    }

    private void Log(string level, string message)
    {
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        _logBuffer.AppendLine($"[{timestamp}] [{level}] {message}");
    }

    public void FlushLogs(string filePath)
    {
        File.WriteAllText(filePath, _logBuffer.ToString());
    }
}
