namespace Engine.Core
{
    public static partial class Diagnostics
    {
        internal interface ILogger
        {
            virtual void Shutdown() { }
            void Log(LogMessage log, bool isBufferedReplay = false);
        }
    }
}
