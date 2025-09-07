namespace poc_tracking.Contracts.Common
{
    /// <summary>
    /// Interface for logging operations
    /// </summary>
    public interface ILogger
    {
        /// <summary>
        /// Logs a debug message
        /// </summary>
        /// <param name="message">The message to log</param>
        /// <param name="args">Optional message arguments</param>
        void LogDebug(string message, params object[] args);

        /// <summary>
        /// Logs an information message
        /// </summary>
        /// <param name="message">The message to log</param>
        /// <param name="args">Optional message arguments</param>
        void LogInformation(string message, params object[] args);

        /// <summary>
        /// Logs a warning message
        /// </summary>
        /// <param name="message">The message to log</param>
        /// <param name="args">Optional message arguments</param>
        void LogWarning(string message, params object[] args);

        /// <summary>
        /// Logs an error message
        /// </summary>
        /// <param name="message">The message to log</param>
        /// <param name="args">Optional message arguments</param>
        void LogError(string message, params object[] args);

        /// <summary>
        /// Logs an error with an exception
        /// </summary>
        /// <param name="exception">The exception to log</param>
        /// <param name="message">The message to log</param>
        /// <param name="args">Optional message arguments</param>
        void LogError(Exception exception, string message, params object[] args);

        /// <summary>
        /// Logs a critical message
        /// </summary>
        /// <param name="message">The message to log</param>
        /// <param name="args">Optional message arguments</param>
        void LogCritical(string message, params object[] args);

        /// <summary>
        /// Logs a critical message with an exception
        /// </summary>
        /// <param name="exception">The exception to log</param>
        /// <param name="message">The message to log</param>
        /// <param name="args">Optional message arguments</param>
        void LogCritical(Exception exception, string message, params object[] args);
    }
}
