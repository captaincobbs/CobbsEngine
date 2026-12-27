using System.Diagnostics;
using System.Drawing;

using Engine.Core.Collections;
using Engine.Core.Settings;
using Engine.Core.Utilities;

using Semver;

namespace Engine.Core
{
    public static partial class Diagnostics
    {
        private const int MAX_LOGS = 1000;

        private static readonly Lock _lock = new();
        private static readonly CircularBuffer<LogMessage> _buffer = new(MAX_LOGS);
        private static ILogger? _logger;

        private static DiagnosticsState _state = DiagnosticsState.Buffering;
        public static bool Initialized
        {
            get
            {
                lock (_lock)
                {
                    return _state == DiagnosticsState.Active;
                }
            }
        }

        private static readonly HashSet<MessageType> _mirroredTypes = [
                MessageType.Message,
                MessageType.Warning,
                MessageType.Error,
                MessageType.Exception,
                MessageType.Debug,
            ];

        // Default typecolors must be known beforehand so buffered console logs can use them
        private static Dictionary<MessageType, Color> _typeColors = new()
        {
            [MessageType.Message] = ColorTranslator.FromHtml("#EEEEEE"),
            [MessageType.Warning] = ColorTranslator.FromHtml("#FF8F00"),
            [MessageType.Error] = ColorTranslator.FromHtml("#FF2A2A"),
            [MessageType.Exception] = ColorTranslator.FromHtml("#C2185B"),
            [MessageType.Assert] = ColorTranslator.FromHtml("#4527A0"),
            [MessageType.Debug] = ColorTranslator.FromHtml("#212AAD"),
        };

        private static bool _detailedLogging = false;

        // Exposed so that DiagnosticsSettings can use these as a default
        internal static IReadOnlyDictionary<MessageType, Color> TypeColors => _typeColors;

        internal static void Initialize(string gameName, SemVersion version, string folderPath, DiagnosticsSettingsSection settings, EngineEnvironment environment)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(folderPath);
            ArgumentException.ThrowIfNullOrWhiteSpace(gameName);
            ArgumentNullException.ThrowIfNull(settings);

            lock (_lock)
            {
                if (_state != DiagnosticsState.Buffering)
                {
                    throw new InvalidOperationException($"[Diagnostics] Cannot initialized while in {_state}.");
                }

                _typeColors = settings.Default.TypeColors.WithOverrides(settings.Settings.TypeColors);
                _detailedLogging = environment.DetailedLogging;

                _logger = new CompositeLogger(gameName, version, folderPath);
                _state = DiagnosticsState.Flushing;
            }

            Flush();
        }

        public static void Shutdown()
        {
            lock (_lock)
            {
                _logger?.Shutdown();
                _logger = null;
                _state = DiagnosticsState.Buffering;
            }
        }

        [StackTraceHidden]
        public static void Message(string message) => Submit(new LogMessage(message, MessageType.Message));

        [StackTraceHidden]
        public static void Warning(string message) => Submit(new LogMessage(message, MessageType.Warning));

        [StackTraceHidden]
        public static void Error(string message) => Submit(new LogMessage(message, MessageType.Error));

        [StackTraceHidden]
        public static void Exception(Exception ex, string message) => Submit(new LogMessage(message, MessageType.Exception, ex));

        [StackTraceHidden]
        public static void Debug(string message) => Submit(new LogMessage(message, MessageType.Debug));

        [StackTraceHidden]
        public static void Assert(bool condition, string message)
        {
            if (!condition)
            {
                Submit(new LogMessage(message, MessageType.Assert));
            }
        }

        [StackTraceHidden]
        public static void Assert(Action function, string message)
        {
            ArgumentNullException.ThrowIfNull(function);
            try
            {
                function();
            }
            catch (Exception ex)
            {
                Submit(new LogMessage(message, MessageType.Assert, ex));
            }
        }

        public static void Time(Action action, string functionName)
        {
            ArgumentNullException.ThrowIfNull(action);
            Stopwatch watch = Stopwatch.StartNew();

            try
            {
                action();
            }
            catch (Exception ex)
            {
                Exception(ex, $"Uncaught exception when timing '{functionName}'.");
                return;
            }
            finally
            {
                watch.Stop();
            }

            Debug($"{functionName} took {watch.ElapsedMilliseconds} ms.");
        }

        private static void Submit(LogMessage message)
        {
            ILogger? logger = null;
            bool mirrorToConsole = false;

            lock (_lock)
            {
                if (_state == DiagnosticsState.Active && _logger is not null)
                {
                    logger = _logger;
                }
                else
                {
                    _buffer.Add(message);
                    mirrorToConsole = _mirroredTypes.Contains(message.Type);
                }
            }

            if (mirrorToConsole)
            {
                WriteConsoleMessage(message);
            }

            logger?.Log(message, isBufferedReplay: false);
        }

        private static void Flush()
        {
            while (true)
            {
                LogMessage[] batch;
                lock (_lock)
                {
                    if (_state != DiagnosticsState.Flushing)
                    {
                        return;
                    }

                    if (_buffer.Count == 0)
                    {
                        _state = DiagnosticsState.Active;
                        return;
                    }

                    batch = _buffer.DrainToArray();
                }

                try
                {
                    foreach (LogMessage message in batch)
                    {
                        _logger?.Log(message, isBufferedReplay: true);
                    }
                }
                catch
                {
                    lock (_lock)
                    {
                        if (_state == DiagnosticsState.Flushing)
                        {
                            RestoreBatch(batch);
                            _logger = null;
                            _state = DiagnosticsState.Buffering;
                        }
                    }

                    throw;
                }
            }
        }

        private static void RestoreBatch(LogMessage[] batch)
        {
            LogMessage[] bufferedDuringFlush = _buffer.DrainToArray();
            foreach (LogMessage message in batch)
            {
                _buffer.Add(message);
            }

            foreach (LogMessage message in bufferedDuringFlush)
            {
                _buffer.Add(message);
            }
        }

        private static void WriteConsoleMessage(LogMessage log)
        {
            string type = $"[{log.Type}]".PadRight(12, ' ').Colorize(_typeColors[log.Type]);
            string output = type + $"[{log.Timestamp:HH:mm:ss:fff}] " + log.Message;

            if (log.Exception is not null)
            {
                output += Environment.NewLine + log.Exception;
            }

            Console.Error.WriteLine(output);
        }

        private enum DiagnosticsState
        {
            Buffering,
            Flushing,
            Active,
        }
    }
}
