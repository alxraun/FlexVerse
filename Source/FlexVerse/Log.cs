// parents: @.frostline/graph/m-log.xml

using System;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using EngineLogLevel = Microsoft.Extensions.Logging.LogLevel;

namespace FlexVerse
{
    /// <summary>Provides the framework-wide structured logging seam. (M-LOG)</summary>
    public static class Log
    {
        /// <summary>Initialised from -FlexVerseLog and adjustable at runtime.</summary>
        public static bool Enabled =
            Array.IndexOf(Environment.GetCommandLineArgs(), "-FlexVerseLog") >= 0;

        /// <summary>Logs a milestone event at the INFO level. (REQ-001)</summary>
        // Release builds compile the call sites out entirely: the mod never
        // touches any log there. Debug builds keep them and gate on Enabled.
        [Conditional("DEBUG")]
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void Info(string @event, params (string key, object value)[] vars)
        {
            Emit("INFO", @event, vars);
        }

        /// <summary>Logs a hot-path event at the DEBUG level.</summary>
        // Release builds compile the call sites out entirely: the mod never
        // touches any log there. Debug builds keep them and gate on Enabled.
        [Conditional("DEBUG")]
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void Debug(string @event, params (string key, object value)[] vars)
        {
            Emit("DEBUG", @event, vars);
        }

        /// <summary>Logs a recoverable problem at the WARNING level.</summary>
        // Release builds compile the call sites out entirely: the mod never
        // touches any log there. Debug builds keep them and gate on Enabled.
        [Conditional("DEBUG")]
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void Warning(string @event, params (string key, object value)[] vars)
        {
            Emit("WARNING", @event, vars);
        }

        /// <summary>Logs a failure at the ERROR level.</summary>
        // Release builds compile the call sites out entirely: the mod never
        // touches any log there. Debug builds keep them and gate on Enabled.
        [Conditional("DEBUG")]
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void Error(string @event, params (string key, object value)[] vars)
        {
            Emit("ERROR", @event, vars);
        }

        private static void Emit(string level, string @event, (string key, object value)[] vars)
        {
            if (!Enabled)
            {
                return;
            }

            DefaultSink(level == "ERROR", $"[FV][{Origin()}][{level}] {@event} {FormatVars(vars)}");
        }

        private static string FormatVars((string key, object value)[] vars)
        {
            if (vars == null || vars.Length == 0)
            {
                return "VARIABLES: {}";
            }

            var sb = new StringBuilder("VARIABLES: {");
            for (var i = 0; i < vars.Length; i++)
            {
                if (i > 0)
                {
                    sb.Append(", ");
                }

                sb.Append(vars[i].key).Append('=').Append(Format(vars[i].value));
            }

            return sb.Append('}').ToString();
        }

        private static string Format(object value)
        {
            if (value == null)
            {
                return "";
            }

            return value is IFormattable f
                ? f.ToString(null, CultureInfo.InvariantCulture)
                : value.ToString();
        }

        private static string Origin()
        {
            var method = new StackFrame(3, false).GetMethod();
            if (method == null)
            {
                return "?:?";
            }

            var type = method.DeclaringType != null ? method.DeclaringType.Name : "?";
            return $"{type}:{method.Name}";
        }

        private static readonly Lazy<Action<bool, string>> Sink = new(CreateSink);

        private static void DefaultSink(bool error, string payload)
        {
            Sink.Value(error, $"[{UnityEngine.Time.frameCount}]{payload}");
        }

        private static Action<bool, string> CreateSink()
        {
#if DEBUG
            // UnityEngine.Debug.Log feeds Verse's 10,000-message counter. Write
            // directly through the engine's synchronized Player.log writer.
            Waylith.Logging.FileLog.CaptureStackTraces = false;
            var method = typeof(Waylith.Logging.FileLog).GetMethod(
                "Write",
                BindingFlags.Static | BindingFlags.NonPublic
            );
            if (method != null)
                return BindFileLog(method);
#endif
            // Offline shims have no Player.log.
            return (_, message) => Console.WriteLine(message);
        }

#if DEBUG
        private static Action<bool, string> BindFileLog(MethodInfo method)
        {
            var write = method.CreateDelegate<Action<EngineLogLevel, string, string, string>>();
            // Waylith flushes errors immediately, including those caught by the UI loop.
            return (error, message) =>
                write(
                    error ? EngineLogLevel.Error : EngineLogLevel.Information,
                    "FlexVerse",
                    message,
                    null
                );
        }
#endif
    }
}
