namespace Engine.Core
{
    public static partial class Diagnostics
    {
        internal class DebuggerLogger : ILogger
        {
            public DebuggerLogger()
            {
            }

            public void Log(LogMessage log, bool isBufferedReplay = false)
            {
                if (isBufferedReplay)
                {
                    return;
                }

                string output = $"[{log.Timestamp:HH:mm:ss:fff}] [{log.Type}] {log.Message}";
                if (log.Exception is not null)
                {
                    output += Environment.NewLine + log.Exception;
                }
                System.Diagnostics.Debug.WriteLine(output);
            }
        }
    }
}
