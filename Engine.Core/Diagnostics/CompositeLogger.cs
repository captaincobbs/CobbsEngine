using Semver;

namespace Engine.Core
{
    public static partial class Diagnostics
    {
        internal class CompositeLogger : ILogger
        {
            private readonly List<ILogger> _loggers;

            internal CompositeLogger(string gameName, SemVersion version, string folderPath)
            {
                _loggers = [
                    new ConsoleLogger(),
                    new DebuggerLogger(),
                    new HTMLLogger(gameName, version, folderPath),
                ];
            }

            public void Shutdown()
            {
                foreach (ILogger logger in _loggers)
                {
                    logger.Shutdown();
                }
            }

            public void Log(LogMessage log, bool isBufferedReplay = false)
            {
                foreach (ILogger logger in _loggers)
                {
                    logger.Log(log, isBufferedReplay);
                }
            }
        }
    }
}
