namespace Engine.Core
{
    public static partial class Diagnostics
    {
        internal class ConsoleLogger : ILogger
        {
            public ConsoleLogger()
            {
            }

            public void Log(LogMessage log, bool isBufferedReplay = false)
            {
                if (isBufferedReplay)
                {
                    return;
                }

                WriteConsoleMessage(log);
            }
        }
    }
}
