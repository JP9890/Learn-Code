namespace CleanCodeAssignments.Comprehensive.Interfaces;

public interface ILoggerService
{
    void LogInfo(string message);
    void LogError(string message);
    void FlushLogs(string filePath);
}
