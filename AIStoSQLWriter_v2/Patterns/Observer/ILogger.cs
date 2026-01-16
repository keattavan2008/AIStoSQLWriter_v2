namespace AIStoSQLWriter_v2.Patterns.Observer
{
    /// <summary>
    /// Observer pattern for logging
    /// </summary>
    public interface ILogger
    {
        void Log(string message);
        void LogError(string message, Exception? exception = null);
        void LogInfo(string message);
        void LogWarning(string message);
    }
}
