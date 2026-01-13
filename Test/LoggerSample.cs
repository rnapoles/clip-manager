using System;
using System.IO;

namespace ClipManager
{
    public class LoggerSample
    {
        public static void Main()
        {
            // Example 1: File logging
            Console.WriteLine("=== File Logging Example ===");
            using (var fileLogger = new Logger("app.log", debugEnabled: true))
            {
                fileLogger.Info("Application started");
                fileLogger.Debug("Debug information");
                fileLogger.Warn("This is a warning");
                fileLogger.Error("An error occurred");
                
                try
                {
                    throw new InvalidOperationException("Sample exception");
                }
                catch (Exception ex)
                {
                    fileLogger.Error("Exception caught", ex);
                }
                
                fileLogger.Fatal("Critical failure");
            }
            Console.WriteLine("Logs written to app.log\n");

            // Example 2: Console logging
            Console.WriteLine("=== Console Logging Example ===");
            var consoleLogger = Logger.Console(debugEnabled: true);
            consoleLogger.Info("Console logging enabled");
            consoleLogger.Debug("Debug mode is on");
            consoleLogger.Warn("Warning message");
            consoleLogger.Error("Error message");
            Console.WriteLine();

            // Example 3: Stream logging (StringWriter for demo)
            Console.WriteLine("=== Stream Logging Example ===");
            using (var stringWriter = new StringWriter())
            {
                var streamLogger = new Logger(stringWriter, debugEnabled: false);
                streamLogger.Info("Info message");
                streamLogger.Debug("This won't appear (debug disabled)");
                streamLogger.Warn("Warning in stream");
                
                Console.WriteLine("Stream output:");
                Console.WriteLine(stringWriter.ToString());
            }

            // Example 4: Debug enabled/disabled
            Console.WriteLine("=== Debug Toggle Example ===");
            var logger = Logger.Console(debugEnabled: false);
            logger.Debug("This won't show");
            Console.WriteLine(string.Format("IsDebugEnabled: {0}", logger.IsDebugEnabled));
            
            logger.IsDebugEnabled = true;
            logger.Debug("Now this will show");
            Console.WriteLine(string.Format("IsDebugEnabled: {0}", logger.IsDebugEnabled));
        }
    }
}
