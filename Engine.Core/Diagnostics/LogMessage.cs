using System.Diagnostics;
using System.Reflection;

namespace Engine.Core
{
    public static partial class Diagnostics
    {
        public readonly struct LogMessage
        {
            public string Message { get; }
            public MessageType Type { get; }
            public Exception? Exception { get; }
            public DateTime Timestamp { get; }
            public string? CallStack { get; }

            [StackTraceHidden]
            public LogMessage(string message, MessageType type, Exception? exception = null)
            {
                Message = message;
                Type = type;
                Exception = exception;
                Timestamp = DateTime.UtcNow;

                if (type is MessageType.Error or MessageType.Exception or MessageType.Assert)
                {
                    CallStack = new StackTrace(2, true).ToString();
                }
            }
        }
    }
}