using System;
using System.IO;

namespace ClipManager
{
    public class Logger : ILogger, IDisposable
    {
        private readonly TextWriter _writer;
        private readonly bool _ownsWriter;
        private bool _isDebugEnabled;

        public bool IsDebugEnabled
        {
            get { return _isDebugEnabled; }
            set { _isDebugEnabled = value; }
        }

        // Constructor for file logging
        public Logger(string filePath, bool debugEnabled = false)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path cannot be null or empty", "filePath");

            // Get the directory path
            var directory = Path.GetDirectoryName(filePath);
            
            // Create directory if it doesn't exist
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                try
                {
                    Directory.CreateDirectory(directory);
                }
                catch (Exception ex)
                {
                    throw new IOException(string.Format("Failed to create directory: {0}", directory), ex);
                }
            }

            // Check if path is writable by attempting to open the file
            try
            {
                _writer = new StreamWriter(filePath, append: true) { AutoFlush = true };
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new UnauthorizedAccessException(string.Format("No write permission for: {0}", filePath), ex);
            }
            catch (DirectoryNotFoundException ex)
            {
                throw new DirectoryNotFoundException(string.Format("Directory not found: {0}", directory), ex);
            }
            catch (Exception ex)
            {
                throw new IOException(string.Format("Failed to open log file: {0}", filePath), ex);
            }

            _ownsWriter = true;
            _isDebugEnabled = debugEnabled;
        }

        // Constructor for stream/console logging
        public Logger(TextWriter writer, bool debugEnabled = false)
        {
            if (writer == null)
                throw new ArgumentNullException("writer");
            _writer = writer;
            _ownsWriter = false;
            _isDebugEnabled = debugEnabled;
        }

        // Static factory for console logging
        public static Logger Console(bool debugEnabled = false)
        {
            return new Logger(System.Console.Out, debugEnabled);
        }

        public void Info(object message)
        {
            Log("INFO", message, null);
        }

        public void Info(object message, Exception exception)
        {
            Log("INFO", message, exception);
        }

        public void Debug(object message)
        {
            if (_isDebugEnabled)
                Log("DEBUG", message, null);
        }

        public void Debug(object message, Exception exception)
        {
            if (_isDebugEnabled)
                Log("DEBUG", message, exception);
        }

        public void Warn(object message)
        {
            Log("WARN", message, null);
        }

        public void Warn(object message, Exception exception)
        {
            Log("WARN", message, exception);
        }

        public void Error(object message)
        {
            Log("ERROR", message, null);
        }

        public void Error(object message, Exception exception)
        {
            Log("ERROR", message, exception);
        }

        public void Fatal(object message)
        {
            Log("FATAL", message, null);
        }

        public void Fatal(object message, Exception exception)
        {
            Log("FATAL", message, exception);
        }

        private void Log(string level, object message, Exception exception)
        {
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            var logMessage = string.Format("[{0}] [{1}] {2}", timestamp, level, message);
            
            _writer.WriteLine(logMessage);
            
            if (exception != null)
            {
                _writer.WriteLine(string.Format("Exception: {0}: {1}", exception.GetType().Name, exception.Message));
                _writer.WriteLine(string.Format("StackTrace: {0}", exception.StackTrace));
            }
        }

        public void Dispose()
        {
            if (_ownsWriter && _writer != null)
            {
                _writer.Dispose();
            }
        }
    }
}
