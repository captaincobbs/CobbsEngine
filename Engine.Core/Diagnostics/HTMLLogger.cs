using System.Drawing;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Channels;

using Engine.Core.Utilities;

using Semver;

namespace Engine.Core
{
    public static partial class Diagnostics
    {
        internal class HTMLLogger : ILogger
        {
            private const string DIAGNOSTICS_FILE_NAME = "Diagnostics - ";
            private const string DIAGNOSTICS_FILE_TYPE = ".html";
            private const string ContinuationMarker = "{ContinuationNotice}";
            private const string LogMarker = "<!-- LOGS -->";

            // Log strings
            private readonly string _templateSuffix = string.Empty;
            private readonly string _templatePrefix = string.Empty;
            private readonly DateTime _startTimestamp;
            private readonly string _diagnosticsFolderPath;

            // Logger data
            private bool _initialized = false;
            private int _partNumber;
            private int _logsInCurrentFile;

            // Serialization
            private readonly Channel<LogMessage> _channel;
            private readonly Task? _worker;
            private StreamWriter? _writer;

            internal HTMLLogger(string gameName, SemVersion version, string folderPath)
            {
                _diagnosticsFolderPath = folderPath;
                _channel = Channel.CreateUnbounded<LogMessage>(
                    new UnboundedChannelOptions()
                    {
                        SingleReader = true,
                        SingleWriter = false,
                    }
                );

                _startTimestamp = DateTime.UtcNow;
                string template = ReplaceVariables(LoadTemplate(), gameName, version);
                if (!template.Contains(ContinuationMarker, StringComparison.Ordinal))
                {
                    throw new InvalidOperationException($"The template file is missing the required continuation marker '{ContinuationMarker}'");
                }

                int markerIndex = template.IndexOf(LogMarker, StringComparison.Ordinal);
                if (markerIndex < 0)
                {
                    throw new InvalidOperationException($"Log marker '{LogMarker}' not found in template");
                }

                _templatePrefix = template[..markerIndex];
                _templateSuffix = template[(markerIndex + LogMarker.Length)..];

                OpenNextFileAsync(isContinuation: false).ConfigureAwait(false).GetAwaiter().GetResult();

                _initialized = true;
                _worker = Task.Run(ConsumeLogsAsync);
            }

            /// <summary>Worker loop, runs in background and writes logs to file in batches as they appear.</summary>
            private async Task ConsumeLogsAsync()
            {
                try
                {
                    while (await _channel.Reader.WaitToReadAsync().ConfigureAwait(false))
                    {
                        // Wait so messages can accumulate
                        await Task.Delay(TimeSpan.FromSeconds(1));
                        int total = -_logsInCurrentFile;
                        while (_channel.Reader.TryRead(out LogMessage log))
                        {
                            if (_logsInCurrentFile >= MAX_LOGS)
                            {
                                await CloseCurrentFileAsync().ConfigureAwait(false);
                                await OpenNextFileAsync(isContinuation: true).ConfigureAwait(false);
                            }

                            string html = FormatMessage(log);
                            await _writer!.WriteLineAsync(html).ConfigureAwait(false);
                            _logsInCurrentFile++;
                        }

                        total += _logsInCurrentFile;
                        Console.WriteLine($"Dumped {total} logs this batch\n");
                        await _writer!.FlushAsync().ConfigureAwait(false);
                    }
                }
                catch (Exception ex)
                {
                    _channel.Writer.TryComplete(ex);
                    Console.Error.WriteLine($"Background writer failed: {ex}.");
                    throw;
                }
            }

            public void Shutdown()
            {
                if (!_initialized)
                {
                    return;
                }

                _initialized = false;
                _channel.Writer.TryComplete();

                try
                {
                    _worker?.GetAwaiter().GetResult();
                }
                finally
                {
                    CloseCurrentFileAsync().GetAwaiter().GetResult();
                }
            }

            public void Log(LogMessage log, bool _ = false)
            {
                if (!_channel.Writer.TryWrite(log))
                {
                    Console.Error.WriteLine($"Dropped log after shutdown: {log.Message}");
                }
            }

            private static string FormatMessage(LogMessage log)
            {
                string type = log.Type.ToString().ToLowerInvariant();
                string label = WebUtility.HtmlEncode(log.Type.ToString());

                string exception = log.Exception is null ? string.Empty : " - " + log.Exception.ToString();
                string message = WebUtility.HtmlEncode(log.Message + exception);

                string details = log.CallStack?.ToString() ?? string.Empty;
                details = details.TrimEnd('\r', '\n');

                string traceHtml = string.Empty;
                string stackHtml = string.Empty;
                if (!string.IsNullOrWhiteSpace(details))
                {
                    string encodedDetails = WebUtility.HtmlEncode(details);

                    traceHtml =
                        "<button type=\"button\" class=\"trace-toggle\" " +
                        "onclick=\"toggleStackTrace(this)\" " +
                        "aria-expanded=\"false\">TRACE</button>";
                    stackHtml =
                        $"<pre hidden>{encodedDetails}</pre>";
                }

                return
                    $"<div class=\"{type} log\">" +
                        $"<span class=\"time\">{log.Timestamp:HH:mm:ss.fff}</span>" +
                        $"<span class=\"flags\">{label}</span>" +
                        traceHtml +
                        $"<span class=\"message\">{message}</span>" +
                        stackHtml +
                    "</div>";
            }

            private static string LoadTemplate()
            {
                Assembly assembly = typeof(HTMLLogger).Assembly;

                using Stream stream = assembly.GetManifestResourceStream("Engine.Core.Templates.LoggerTemplate.html") ?? throw new InvalidOperationException("HTML Log template was not found");
                using StreamReader reader = new(stream);
                return reader.ReadToEnd();
            }

            private async Task OpenNextFileAsync(bool isContinuation)
            {
                if (isContinuation)
                {
                    _partNumber++;
                }

                _logsInCurrentFile = 0;

                string fileName = GetFileName();
                _writer = new StreamWriter(fileName, append: false, encoding: Encoding.UTF8);
                string notice = isContinuation ? $"Continuation #{_partNumber}" : string.Empty;
                string prefix = _templatePrefix.Replace(ContinuationMarker, WebUtility.HtmlEncode(notice));

                await _writer.WriteAsync(prefix).ConfigureAwait(false);
                await _writer.FlushAsync().ConfigureAwait(false);
            }

            private async Task CloseCurrentFileAsync()
            {
                if (_writer is null)
                {
                    return;
                }

                await _writer.WriteAsync(_templateSuffix).ConfigureAwait(false);
                await _writer.FlushAsync().ConfigureAwait(false);
                await _writer.DisposeAsync().ConfigureAwait(false);

                _writer = null;
            }

            private string ReplaceVariables(string template, string gameName, SemVersion version)
            {
                StringBuilder stringBuilder = new(template.Length + 256);
                stringBuilder.Append(template);

                stringBuilder.Replace("{GameName}", WebUtility.HtmlEncode(gameName));
                stringBuilder.Replace("{GameVersion}", WebUtility.HtmlEncode(version.ToString()));
                stringBuilder.Replace("{EngineVersion}", WebUtility.HtmlEncode(Engine.Version.ToString()));
                stringBuilder.Replace("{InitialTime}", _startTimestamp.ToString("yyyy-MM-dd HH:mm:ss"));

                foreach ((MessageType type, Color color) in _typeColors)
                {
                    stringBuilder.Replace($"{{Background{type}}}", ColorTranslator.ToHtml(color));
                    stringBuilder.Replace($"{{Color{type}}}", ColorTranslator.ToHtml(GetFontColor(color)));
                }

                return stringBuilder.ToString();
            }


            private static Color GetFontColor(Color backgroundColor)
            {
                return ColorUtilities.ShiftBrightness(backgroundColor.A, backgroundColor.B, backgroundColor.G, backgroundColor.B, 0.85f);
            }

            private string GetFileName()
            {
                string suffix = _partNumber == 0 ? string.Empty : $" ({_partNumber})";
                return Path.Combine(_diagnosticsFolderPath, $"{DIAGNOSTICS_FILE_NAME}{_startTimestamp:yyyy-MM-dd_'@'HH-mm-ss}{suffix}{DIAGNOSTICS_FILE_TYPE}");
            }
        }
    }
}
