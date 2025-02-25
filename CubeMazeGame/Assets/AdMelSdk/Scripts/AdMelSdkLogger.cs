namespace AdMel
{
    /// <summary>
    /// Provides logging functionality for the AdMel SDK with support for different log levels.
    /// </summary>    
    public static class AdMelSdkLogger
    {
        /// <summary>
        /// Represents the different levels of logging.
        /// </summary>        
        public enum LogLevel
        {
            None,
            Error,
            Warning,
            Info,
            Debug
        }

        /// <summary>
        /// Gets or sets the current log level. 
        /// Determines the minimum level of messages that will be logged.
        /// </summary>        
        public static LogLevel CurrentLogLevel { get; set; } = LogLevel.Debug;

        /// <summary>
        /// Logs a debug message if the current log level is Debug or higher.
        /// </summary>
        /// <param name="message">The message to log.</param>        
        public static void Debug(string message)
        {
            if (CurrentLogLevel >= LogLevel.Debug)
            {
                UnityEngine.Debug.Log($"[AdMelSdk][DEBUG]: {message}");
            }
        }

        /// <summary>
        /// Logs an informational message if the current log level is Info or higher.
        /// </summary>
        /// <param name="message">The message to log.</param>        
        public static void Info(string message)
        {
            if (CurrentLogLevel >= LogLevel.Info)
            {
                UnityEngine.Debug.Log($"[AdMelSdk][INFO]: {message}");
            }
        }

        /// <summary>
        /// Logs a warning message if the current log level is Warning or higher.
        /// </summary>
        /// <param name="message">The message to log.</param>        
        public static void Warning(string message)
        {
            if (CurrentLogLevel >= LogLevel.Warning)
            {
                UnityEngine.Debug.LogWarning($"[AdMelSdk][WARNING]: {message}");
            }
        }

        /// <summary>
        /// Logs an error message if the current log level is Error or higher.
        /// </summary>
        /// <param name="message">The message to log.</param>        
        public static void Error(string message)
        {
            if (CurrentLogLevel >= LogLevel.Error)
            {
                UnityEngine.Debug.LogError($"[AdMelSdk][ERROR]: {message}");
            }
        }
    }
}