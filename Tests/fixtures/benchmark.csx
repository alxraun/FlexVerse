// parents: @.frostline/graph/m-pytest-performance.xml
#load "../lib/assert.csx"
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using FlexVerse;
using RimWorld;
using UnityEngine;
using Verse;
using EngineApplication = Waylith.EngineApplication;
using EngineWindow = Waylith.EngineWindow;
using Waylith.Graphics.Textures;

/// <summary>Marker data for one timed UI pass.</summary>
public sealed class BenchPassInfo
{
    public bool DidLayout;
    public int Calls;
    public int EventType = -1;
    public int EventTypeAfter = -1;
    public string EventName;
    public string EventNameAfter;
}

public delegate void BenchRender(Rect rect, BenchPassInfo info);

/// <summary>One independent benchmark implementation. A fresh scene is built per measurement.</summary>
public sealed class BenchScene : IDisposable
{
    public string Name = "bench";
    public float Width = 520f;
    public float Height = 420f;
    public bool Resizeable;
    public BenchRender Render;
    public Action DisposeAction;
    public Action OnReady;
    public Action OnRecordStart;
    public Action OnRecordEnd;
    public Func<int, Vector2> SizeForFrame;
    public Vector2? ParkLocal;
    public object Tag;

    public void Draw(Rect rect, BenchPassInfo info) => Render(rect, info);

    public void Dispose()
    {
        var dispose = DisposeAction;
        DisposeAction = null;
        dispose?.Invoke();
    }
}

public class BenchScrollView : ScrollView
{
    public Behavior<Vector2> Position => ScrollPosition;

    public void SetPosition(Behavior<Vector2> position) => ScrollPosition = position;
}

/// <summary>Preallocated raw sample storage for one measured phase.</summary>
public sealed class BenchRecorder
{
    public const int MaxPassesPerFrame = 16;

    readonly int _frames;
    readonly long _frequency = Stopwatch.Frequency;
    readonly long[] _boundaryTs;
    readonly double[] _frameMs;
    readonly int[] _boundaryGc0;
    readonly int[] _boundaryGc1;
    readonly int[] _boundaryGc2;

    readonly long[] _passStart;
    readonly long[] _passEnd;
    readonly long[] _passAlloc;
    readonly int[] _passFrame;
    readonly int[] _passInFrame;
    readonly int[] _passEvent;
    readonly int[] _passEventAfter;
    readonly string[] _passEventName;
    readonly string[] _passEventNameAfter;
    readonly byte[] _passLayout;
    readonly int[] _passCalls;
    readonly bool _frameOnly;

    int _passCount;
    bool _armed;
    bool _started;
    bool _complete;
    bool _overflow;
    int _frameIndex;
    int _framePassCount;
    int _pendingPassInFrame;

    public BenchRecorder(int frames, bool frameOnly = false)
    {
        _frames = frames;
        _frameOnly = frameOnly;
        _boundaryTs = new long[frames + 1];
        _frameMs = frameOnly ? new double[frames] : null;
        _boundaryGc0 = new int[frames + 1];
        _boundaryGc1 = new int[frames + 1];
        _boundaryGc2 = new int[frames + 1];
        var capacity = frames * MaxPassesPerFrame;
        _passStart = new long[capacity];
        _passEnd = new long[capacity];
        _passAlloc = new long[capacity];
        _passFrame = new int[capacity];
        _passInFrame = new int[capacity];
        _passEvent = new int[capacity];
        _passEventAfter = new int[capacity];
        _passEventName = new string[capacity];
        _passEventNameAfter = new string[capacity];
        _passLayout = new byte[capacity];
        _passCalls = new int[capacity];
    }

    public int PassCount => _passCount;
    public bool Complete => _complete;
    public bool Overflow => _overflow;
    public bool FrameOnly => _frameOnly;

    public void Arm() => _armed = true;

    /// <summary>
    /// Records one frame without a UI pass. The interval is the engine's own frame delta
    /// (Time.unscaledDeltaTime): no window callback exists to timestamp, and the harness
    /// frame callback fires once per two game frames.
    /// </summary>
    public bool Tick(double frameMs)
    {
        Assert.True(_frameOnly, "BenchRecorder.Tick requires a frame-only recorder");
        BeginPass(true, 0);
        if (_complete)
            return true;
        if (_started)
            _frameMs[_frameIndex] = frameMs;
        return false;
    }

    void SetBoundary(int index, long timestamp)
    {
        _boundaryTs[index] = timestamp;
        _boundaryGc0[index] = GC.CollectionCount(0);
        _boundaryGc1[index] = GC.CollectionCount(1);
        _boundaryGc2[index] = GC.CollectionCount(2);
    }

    public bool BeginPass(bool newFrame, long nowTimestamp)
    {
        if (_complete || !_armed || _overflow)
            return false;

        if (newFrame)
        {
            if (!_started)
            {
                _started = true;
                _frameIndex = 0;
                _framePassCount = 0;
                SetBoundary(0, nowTimestamp);
            }
            else if (_frameIndex == _frames - 1)
            {
                SetBoundary(_frames, nowTimestamp);
                _complete = true;
                _armed = false;
                return false;
            }
            else
            {
                _frameIndex++;
                _framePassCount = 0;
                SetBoundary(_frameIndex, nowTimestamp);
            }
        }

        if (!_started)
            return false;

        if (_frameOnly)
            return false;

        if (_framePassCount >= MaxPassesPerFrame || _passCount >= _passStart.Length)
        {
            _overflow = true;
            return false;
        }

        _pendingPassInFrame = _framePassCount++;
        return true;
    }

    public void EndPass(
        long start,
        long end,
        long startAlloc,
        long endAlloc,
        bool didLayout,
        int calls,
        int eventType,
        int eventTypeAfter,
        string eventName,
        string eventNameAfter
    )
    {
        Assert.False(_frameOnly, "frame-only recorder cannot record UI passes");

        if (_overflow || _passCount >= _passStart.Length)
        {
            _overflow = true;
            return;
        }

        var index = _passCount++;
        _passStart[index] = start;
        _passEnd[index] = end;
        _passAlloc[index] = endAlloc - startAlloc;
        _passFrame[index] = _frameIndex;
        _passInFrame[index] = _pendingPassInFrame;
        _passEvent[index] = eventType;
        _passEventAfter[index] = eventTypeAfter;
        _passEventName[index] = eventName;
        _passEventNameAfter[index] = eventNameAfter;
        _passLayout[index] = didLayout ? (byte)1 : (byte)0;
        _passCalls[index] = calls;
    }

    static string Clean(string value) =>
        (value ?? "")
            .Replace('\t', ' ')
            .Replace('\r', ' ')
            .Replace('\n', ' ');

    public void Export(
        string caseId,
        string scenario,
        string workload,
        string kind,
        string phase,
        string variant,
        int size,
        string scope,
        int warmup,
        int frames,
        string notes
    )
    {
        Assert.False(_overflow, $"{caseId}: benchmark sample storage overflowed");
        Assert.True(_complete, $"{caseId}: benchmark did not collect {frames} complete frames");
        Assert.Equal(frames, _frames);

        var passesPerFrame = new int[frames];
        for (var i = 0; i < _passCount; i++)
            passesPerFrame[_passFrame[i]]++;

        if (!_frameOnly)
            for (var i = 0; i < frames; i++)
                Assert.True(passesPerFrame[i] > 0, $"{caseId}: frame {i} recorded no UI pass");

        var invariant = CultureInfo.InvariantCulture;
        Console.WriteLine(
            $"BENCH_CASE\t{Clean(caseId)}\t{Clean(scenario)}\t{Clean(kind)}\t{Clean(phase)}\t{Clean(variant)}\t{Clean(workload)}\t{size}\t{Clean(scope)}\t{warmup}\t{frames}\t{Clean(notes)}"
        );

        for (var i = 0; i < frames; i++)
        {
            var frameMs = _frameOnly
                ? _frameMs[i]
                : (_boundaryTs[i + 1] - _boundaryTs[i]) * 1000.0 / _frequency;
            Assert.True(
                double.IsFinite(frameMs) && frameMs > 0,
                $"{caseId}: invalid frame {i} time {frameMs}"
            );
            var gc0 = _boundaryGc0[i + 1] - _boundaryGc0[i];
            var gc1 = _boundaryGc1[i + 1] - _boundaryGc1[i];
            var gc2 = _boundaryGc2[i + 1] - _boundaryGc2[i];
            Assert.True(gc0 >= 0 && gc1 >= 0 && gc2 >= 0, $"{caseId}: negative GC delta");
            Console.WriteLine(
                FormattableString.Invariant(
                    $"BENCH_FRAME\t{Clean(caseId)}\t{i}\t{frameMs:R}\t{gc0}\t{gc1}\t{gc2}\t{passesPerFrame[i]}"
                )
            );
        }

        for (var i = 0; i < _passCount; i++)
        {
            var ms = (_passEnd[i] - _passStart[i]) * 1000.0 / _frequency;
            Assert.True(
                double.IsFinite(ms) && ms >= 0,
                $"{caseId}: invalid pass time {ms}"
            );
            Assert.True(_passAlloc[i] >= 0, $"{caseId}: negative pass allocation");
            Console.WriteLine(
                FormattableString.Invariant(
                    $"BENCH_PASS\t{Clean(caseId)}\t{_passFrame[i]}\t{_passInFrame[i]}\t{_passEvent[i]}\t{Clean(_passEventName[i])}\t{_passEventAfter[i]}\t{Clean(_passEventNameAfter[i])}\t{_passLayout[i]}\t{_passCalls[i]}\t{ms:R}\t{_passAlloc[i]}"
                )
            );
        }
    }
}

public sealed class BenchmarkWindow : Window
{
    public const float ChromeMargin = 18f;

    readonly BenchScene _scene;
    readonly BenchPassInfo _passInfo = new();
    long _lastPassFrame = -1;
    int _lastResizeFrame = -1;
    int _resizeTick;
    Vector2 _currentSize;
    int _frameCount;

    public BenchmarkWindow(string label, BenchScene scene)
    {
        Label = label;
        Scene = scene;
        _currentSize = new Vector2(scene.Width, scene.Height);
        doCloseX = false;
        closeOnAccept = false;
        closeOnCancel = false;
        resizeable = scene.Resizeable;
        draggable = false;
        absorbInputAroundWindow = false;
        drawShadow = false;
        focusWhenOpened = false;
        optionalTitle = null;
    }

    public string Label { get; }
    public BenchScene Scene { get; }
    public BenchRecorder Recorder;
    public int FrameCount => _frameCount;
    public long LastPassFrame => _lastPassFrame;
    public Rect ContentRect { get; private set; }
    public override Vector2 InitialSize => _currentSize;

    public override void WindowOnGUI()
    {
        if (Scene.SizeForFrame != null)
        {
            var frame = Time.frameCount;
            if (frame != _lastResizeFrame)
            {
                _lastResizeFrame = frame;
                _currentSize = Scene.SizeForFrame(_resizeTick++);
                windowRect = new Rect(
                    windowRect.x,
                    windowRect.y,
                    Mathf.Round(_currentSize.x),
                    Mathf.Round(_currentSize.y)
                );
            }
        }
        base.WindowOnGUI();
    }

    public override void DoWindowContents(Rect inRect)
    {
        ContentRect = inRect;
        var frame = Time.frameCount;
        var newFrame = frame != _lastPassFrame;
        _lastPassFrame = frame;
        if (newFrame)
            _frameCount++;

        // Capture the IMGUI event type before the scene runs: the scene may consume it
        // (Event.current.Use() turns it into Used) and the stored type must stay the input one.
        var eventType = Event.current != null ? (int)Event.current.type : -1;
        // Enum names come from the game itself and are resolved outside the timed region.
        var eventName = Event.current != null ? Event.current.type.ToString() : "None";
        _passInfo.EventType = eventType;
        _passInfo.EventName = eventName;
        _passInfo.EventTypeAfter = -1;
        _passInfo.EventNameAfter = null;

        var recorder = Recorder;
        var record = false;
        long passStart = 0;
        long passStartAlloc = 0;
        if (recorder != null)
        {
            var now = Stopwatch.GetTimestamp();
            record = recorder.BeginPass(newFrame, now);
            if (record)
            {
                passStart = Stopwatch.GetTimestamp();
                passStartAlloc = GC.GetAllocatedBytesForCurrentThread();
            }
        }

        _passInfo.DidLayout = false;
        _passInfo.Calls = 0;
        Scene.Draw(inRect, _passInfo);
        _passInfo.EventTypeAfter = Event.current != null ? (int)Event.current.type : -1;

        if (record)
        {
            var passEnd = Stopwatch.GetTimestamp();
            var passEndAlloc = GC.GetAllocatedBytesForCurrentThread();
            _passInfo.EventNameAfter = Event.current != null ? Event.current.type.ToString() : "None";
            recorder.EndPass(
                passStart,
                passEnd,
                passStartAlloc,
                passEndAlloc,
                _passInfo.DidLayout,
                _passInfo.Calls,
                eventType,
                _passInfo.EventTypeAfter,
                eventName,
                _passInfo.EventNameAfter
            );
        }
    }

    public (int X, int Y) PixelPoint(float localX, float localY)
    {
        var scale = Prefs.UIScale;
        var contentX = windowRect.x + ChromeMargin + localX;
        var contentY = windowRect.y + ChromeMargin + localY;
        var (frameWidth, frameHeight) = Rwh.Screen.Resolution;
        var x = (int)Math.Round(contentX * scale);
        var y = (int)Math.Round(contentY * scale);
        Assert.True(
            x >= 0 && x < frameWidth && y >= 0 && y < frameHeight,
            $"point ({x},{y}) is outside the {frameWidth}x{frameHeight} frame"
        );
        return (x, y);
    }

    public (int X, int Y, int Width, int Height) ContentPixels()
    {
        var scale = Prefs.UIScale;
        var (frameWidth, frameHeight) = Rwh.Screen.Resolution;
        var guiWidth = windowRect.width - ChromeMargin * 2f;
        var guiHeight = windowRect.height - ChromeMargin * 2f;
        Assert.True(
            guiWidth > 0f && guiHeight > 0f,
            "benchmark window content area has no positive size"
        );
        var x = (int)Math.Round((windowRect.x + ChromeMargin) * scale);
        var y = (int)Math.Round((windowRect.y + ChromeMargin) * scale);
        var width = (int)Math.Round(guiWidth * scale);
        var height = (int)Math.Round(guiHeight * scale);
        x = Math.Clamp(x, 0, Math.Max(0, frameWidth - 1));
        y = Math.Clamp(y, 0, Math.Max(0, frameHeight - 1));
        width = Math.Clamp(width, 1, frameWidth - x);
        height = Math.Clamp(height, 1, frameHeight - y);
        return (x, y, width, height);
    }

    public async Task<string> Shot(string state)
    {
        Assert.True(!string.IsNullOrWhiteSpace(state), "screenshot state is required");
        Assert.True(
            state.All(c => char.IsLetterOrDigit(c) || c == '_' || c == '-'),
            $"screenshot state '{state}' may only contain letters, digits, '_' and '-'"
        );
        await Rwh.WaitFrames(2);
        var (x, y, width, height) = ContentPixels();
        var label = Bench.Sanitize(Label);
        var fileName = $"perf__{label}__{state}.png";
        var path = await Rwh.Screen.Screenshot(x, y, width, height, fileName);
        Console.WriteLine(
            $"BENCH_SHOT\t{Bench.Clean(Label)}\t{state}\t{path}\t{width}\t{height}"
        );
        return path;
    }
}

public static class Bench
{
    public const int WarmupFrames = 120;
    public const int MeasuredFrames = 600;
    public const int TargetFrameRate = 144;
    static bool _pacingReportedFresh;

    public static string Clean(string value) =>
        (value ?? "").Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' ');

    public static string Sanitize(string value)
    {
        var builder = new StringBuilder();
        foreach (var c in value ?? "bench")
            builder.Append(char.IsLetterOrDigit(c) || c == '_' || c == '-' ? c : '-');
        return builder.Length == 0 ? "bench" : builder.ToString();
    }

    static string Invariant(double value) =>
        value.ToString("R", CultureInfo.InvariantCulture);

    public static void VerifyReleaseEnvironment()
    {
        var flexConfig =
            typeof(FVUI).Assembly.GetCustomAttribute<AssemblyConfigurationAttribute>()?.Configuration
            ?? "";
        var explorerConfig =
            typeof(FlexVerse.Test.Explorer.ExplorerMod)
                .Assembly.GetCustomAttribute<AssemblyConfigurationAttribute>()
                ?.Configuration
            ?? "";
        Assert.Equal("Release", flexConfig, "FlexVerse assembly must be built in Release");
        Assert.Equal(
            "Release",
            explorerConfig,
            "FlexVerse.Test.Explorer assembly must be built in Release"
        );
        Assert.False(FlexVerse.Log.Enabled, "FlexVerse logging must be disabled in benchmarks");
        var args = Environment.GetCommandLineArgs();
        Assert.False(
            args.Any(a => string.Equals(a, "-FlexVerseLog", StringComparison.OrdinalIgnoreCase)),
            "benchmark run must not pass -FlexVerseLog"
        );
        Assert.False(
            args.Any(a => string.Equals(a, "-FlexVerseExplorer", StringComparison.OrdinalIgnoreCase)),
            "benchmark run must not pass -FlexVerseExplorer"
        );
        Assert.False(
            Find.WindowStack.Windows.Any(w => w is FlexVerse.Test.Explorer.Explorer),
            "Explorer window must be closed during benchmarks"
        );
    }

    public static void BeginScenario(string scenario)
    {
        VerifyReleaseEnvironment();
        // Pin frame pacing explicitly: under -NoWindow the Waylith monitor-refresh
        // safety net can latch to the display cap at an arbitrary moment (or never),
        // which makes whole-frame timings incomparable between sessions. An explicit
        // override disables the safety net and paces every session to the same cap.
        Application.targetFrameRate = TargetFrameRate;
        EngineWindow.TargetFrameRateOverride = TargetFrameRate;
        var flexAssembly = typeof(FVUI).Assembly;
        var explorerAssembly = typeof(FlexVerse.Test.Explorer.ExplorerMod).Assembly;
        var mods = string.Join(
            ",",
            LoadedModManager.RunningModsListForReading.Select(m => m.PackageId)
        );
        var (width, height) = Rwh.Screen.Resolution;
        var invariant = CultureInfo.InvariantCulture;
        void Env(string key, string value) =>
            Console.WriteLine($"BENCH_ENV\t{key}\t{Clean(value)}");

        Env("scenario", scenario);
        Env("build.flexverse", flexAssembly.GetCustomAttribute<AssemblyConfigurationAttribute>()?.Configuration);
        Env("build.explorer", explorerAssembly.GetCustomAttribute<AssemblyConfigurationAttribute>()?.Configuration);
        Env("flexverse_log_enabled", FlexVerse.Log.Enabled.ToString());
        Env("explorer_open", "False");
        Env("mods", mods);
        Env("resolution", $"{width}x{height}");
        // Persisted Prefs screen size: under -NoWindow it selects the frame pacing
        // (640x540 paces at the monitor refresh, 1280x1080 runs uncapped).
        Env("prefs_screen_size", $"{Prefs.ScreenWidth}x{Prefs.ScreenHeight}");
        Env("ui_scale", Prefs.UIScale.ToString("R", invariant));
        Env("monitor_refresh_rate_hz", EngineWindow.MonitorRefreshRate.ToString("R", invariant));
        Env(
            "screen_refresh_rate_hz",
            Screen.currentResolution.refreshRateRatio.value.ToString("R", invariant)
        );
        Env("application_target_frame_rate", Application.targetFrameRate.ToString(invariant));
        Env("engine_window_target_frame_rate", EngineWindow.TargetFrameRate.ToString(invariant));
        Env(
            "engine_window_target_frame_rate_override",
            EngineWindow.TargetFrameRateOverride?.ToString(invariant) ?? "none"
        );
        Env("frame_rate_cap", EngineApplication.FrameRateCapDescription);
        Env("unity_version", Application.unityVersion);
        Env("rimworld_version", VersionControl.CurrentVersionString);
        Env("vsync_count", QualitySettings.vSyncCount.ToString(invariant));
        Env("processor_count", Environment.ProcessorCount.ToString(invariant));
        Env("os", RuntimeInformation.OSDescription);
        Env("runtime", RuntimeInformation.FrameworkDescription);
        Env("flexverse_assembly", flexAssembly.Location);
        Env("explorer_assembly", explorerAssembly.Location);
        Env("command_line", string.Join(" ", Environment.GetCommandLineArgs()));
        _pacingReportedFresh = false;
    }

    static void ReportPacingAfterFrames()
    {
        if (_pacingReportedFresh)
            return;
        _pacingReportedFresh = true;
        var invariant = CultureInfo.InvariantCulture;
        Console.WriteLine(
            $"BENCH_ENV\tapplication_target_frame_rate\t{Application.targetFrameRate.ToString(invariant)}"
        );
        Console.WriteLine(
            $"BENCH_ENV\tengine_window_target_frame_rate\t{EngineWindow.TargetFrameRate.ToString(invariant)}"
        );
        Console.WriteLine(
            $"BENCH_ENV\tengine_window_target_frame_rate_override\t{EngineWindow.TargetFrameRateOverride?.ToString(invariant) ?? "none"}"
        );
        Console.WriteLine(
            $"BENCH_ENV\tframe_rate_cap\t{Clean(EngineApplication.FrameRateCapDescription)}"
        );
    }

    public static async Task<BenchmarkWindow> Open(BenchScene scene, string label)
    {
        Assert.NotNull(scene, "benchmark scene is required");
        Assert.NotNull(scene.Render, "benchmark scene render callback is required");
        while (
            Find.WindowStack.TryRemoveAssignableFromType(
                typeof(Dialog_MessageBox),
                doCloseSound: false
            )
        ) { }

        var window = new BenchmarkWindow(label, scene);
        Find.WindowStack.Add(window);
        try
        {
            await Rwh.WaitFrames(2);
            ReportPacingAfterFrames();
            Assert.True(Find.WindowStack.IsOpen(window), "benchmark window closed unexpectedly");
            Assert.True(
                Find.WindowStack.GetsInput(window),
                "another open window absorbs input around the benchmark window"
            );
            if (scene.ParkLocal is { } park)
            {
                var point = window.PixelPoint(park.x, park.y);
                await Rwh.Mouse.Move(point.X, point.Y);
            }
            else
            {
                await Rwh.Mouse.Move(1, 1);
            }
            await Rwh.WaitFrames(1);
            scene.OnReady?.Invoke();
            if (scene.OnReady != null)
                await Rwh.WaitFrames(2);
            return window;
        }
        catch
        {
            Close(window);
            throw;
        }
    }

    public static void Close(BenchmarkWindow window)
    {
        if (window == null)
            return;
        window.Recorder = null;
        try
        {
            if (Find.WindowStack.IsOpen(window))
                Find.WindowStack.TryRemove(window, doCloseSound: false);
        }
        finally
        {
            window.Scene.Dispose();
        }
    }

    public static async Task Measure(
        string caseId,
        string scenario,
        string workload,
        string kind,
        string phase,
        string variant,
        int size,
        string scope,
        Func<BenchScene> create,
        string notes = "",
        int warmup = WarmupFrames,
        int frames = MeasuredFrames
    )
    {
        Assert.NotNull(create, "benchmark scene factory is required");
        var scene = create();
        var window = await Open(scene, caseId);
        try
        {
            await Rwh.WaitFrames(warmup);
            scene.OnRecordStart?.Invoke();
            var recorder = new BenchRecorder(frames);
            window.Recorder = recorder;
            recorder.Arm();
            var waited = 0;
            while (!recorder.Complete)
            {
                await Rwh.WaitFrames(1);
                waited++;
                Assert.True(
                    waited <= frames + 120,
                    $"{caseId}: benchmark did not complete after {waited} frames"
                );
            }
            window.Recorder = null;
            scene.OnRecordEnd?.Invoke();
            recorder.Export(
                caseId,
                scenario,
                workload,
                kind,
                phase,
                variant,
                size,
                scope,
                warmup,
                frames,
                notes
            );
        }
        finally
        {
            Close(window);
        }
    }

    public static void Check(
        string workload,
        int size,
        string kind,
        string detail,
        int screenshots = 0
    )
    {
        Console.WriteLine(
            $"BENCH_CHECK\t{Clean(workload)}\t{size}\t{Clean(kind)}\t{Clean(detail)}\t{screenshots}"
        );
    }

    /// <summary>
    /// Frame-only measurement without any benchmark window: whole-frame intervals of an
    /// </summary>
    public static async Task MeasureFrames(
        string caseId,
        string scenario,
        string workload,
        string kind,
        string phase,
        string variant,
        int size,
        string scope,
        string notes = "",
        int warmup = WarmupFrames,
        int frames = MeasuredFrames
    )
    {
        Assert.True(
            !Find.WindowStack.Windows.Any(w => w is BenchmarkWindow),
            $"{caseId}: another benchmark window is open"
        );
        await Rwh.Mouse.Move(1, 1);
        await Rwh.WaitFrames(warmup);
        ReportPacingAfterFrames();
        var recorder = new BenchRecorder(frames, frameOnly: true);
        recorder.Arm();
        var waited = 0;
        while (!recorder.Complete)
        {
            await Rwh.WaitFrames(1);
            recorder.Tick(UnityEngine.Time.unscaledDeltaTime * 1000.0);
            waited++;
            Assert.True(
                waited <= frames + 120,
                $"{caseId}: frame-only benchmark did not complete after {waited} frames"
            );
        }
        recorder.Export(
            caseId,
            scenario,
            workload,
            kind,
            phase,
            variant,
            size,
            scope,
            warmup,
            frames,
            notes
        );
    }

    public static void AssertRect(
        WidgetEngine engine,
        string key,
        Rect expected,
        float tolerance = 0.75f,
        string message = null
    )
    {
        Assert.NotNull(engine, "widget engine is required");
        var widget = engine.GetInstanceByKey(key);
        Assert.NotNull(widget, $"{message ?? key}: widget instance is not mounted");
        Assert.True(
            engine.GetLayoutResults().TryGetValue(widget, out var actual),
            $"{message ?? key}: widget has no published layout rect"
        );
        Assert.True(
            Math.Abs(actual.x - expected.x) <= tolerance
                && Math.Abs(actual.y - expected.y) <= tolerance
                && Math.Abs(actual.width - expected.width) <= tolerance
                && Math.Abs(actual.height - expected.height) <= tolerance,
            $"{message ?? key}: expected layout {expected}, got {actual}"
        );
    }

    public static void AssertRootRect(
        WidgetEngine engine,
        Rect expected,
        float tolerance = 0.75f,
        string message = "root"
    )
    {
        Assert.NotNull(engine, "widget engine is required");
        var widget = engine.GetRoot();
        Assert.NotNull(widget, $"{message}: root widget is not mounted");
        Assert.True(
            engine.GetLayoutResults().TryGetValue(widget, out var actual),
            $"{message}: root has no published layout rect"
        );
        Assert.True(
            Math.Abs(actual.x - expected.x) <= tolerance
                && Math.Abs(actual.y - expected.y) <= tolerance
                && Math.Abs(actual.width - expected.width) <= tolerance
                && Math.Abs(actual.height - expected.height) <= tolerance,
            $"{message}: expected layout {expected}, got {actual}"
        );
    }

    public static string ResolveScreenshotPath(string path)
    {
        Assert.True(!string.IsNullOrWhiteSpace(path), "screenshot path is required");
        if (File.Exists(path))
            return path;
        var relative = Path.Combine(".rwh", "runs", "latest", "screenshots", Path.GetFileName(path));
        Assert.True(File.Exists(relative), $"screenshot file not found: {path}");
        return relative;
    }

    public static void AssertScreenshotsEqual(string baselinePath, string observedPath, string label)
    {
        var baselineFile = ResolveScreenshotPath(baselinePath);
        var observedFile = ResolveScreenshotPath(observedPath);
        var baseline = PngDecoder.TryDecodeRgba32(
            File.ReadAllBytes(baselineFile),
            out var baselineWidth,
            out var baselineHeight
        );
        var observed = PngDecoder.TryDecodeRgba32(
            File.ReadAllBytes(observedFile),
            out var observedWidth,
            out var observedHeight
        );
        Assert.NotNull(baseline, $"{label}: cannot decode baseline screenshot {baselinePath}");
        Assert.NotNull(observed, $"{label}: cannot decode observed screenshot {observedPath}");
        Assert.Equal(baselineWidth, observedWidth, $"{label}: screenshot width differs");
        Assert.Equal(baselineHeight, observedHeight, $"{label}: screenshot height differs");

        var differing = 0;
        var maxDelta = 0;
        var firstX = -1;
        var firstY = -1;
        for (var pixel = 0; pixel < baselineWidth * baselineHeight; pixel++)
        {
            var offset = pixel * 4;
            var dr = Math.Abs(baseline[offset] - observed[offset]);
            var dg = Math.Abs(baseline[offset + 1] - observed[offset + 1]);
            var db = Math.Abs(baseline[offset + 2] - observed[offset + 2]);
            var delta = Math.Max(dr, Math.Max(dg, db));
            if (delta == 0)
                continue;
            if (differing == 0)
            {
                firstX = pixel % baselineWidth;
                firstY = pixel / baselineWidth;
            }
            differing++;
            if (delta > maxDelta)
                maxDelta = delta;
        }
        Assert.True(
            differing == 0,
            $"{label}: screenshots differ in {differing} of {baselineWidth * baselineHeight} pixels (max channel delta {maxDelta}, first at {firstX},{firstY})"
        );
    }

    public static void AssertApprox(double expected, double actual, double tolerance, string message)
    {
        Assert.True(
            Math.Abs(expected - actual) <= tolerance,
            $"{message}: expected {Invariant(expected)} (+/-{Invariant(tolerance)}), got {Invariant(actual)}"
        );
    }

    public static string ShotLine(string label, string state, string path) =>
        $"screenshot {label}/{state}: {path}";
}

/// <summary>Idiomatic native IMGUI drawing matching the FlexVerse widget calls.</summary>
public static class BenchDraw
{
    public static void Background(Rect rect, Color color)
    {
        if (color.a > 0f && rect.width > 0f && rect.height > 0f)
            Widgets.DrawBoxSolid(rect, color);
    }

    public static void Border(Rect rect, Color color, float thickness)
    {
        if (color.a <= 0f || thickness <= 0f || rect.width <= 0f || rect.height <= 0f)
            return;
        var top = Mathf.Min(rect.height, thickness);
        var bottom = Mathf.Min(Mathf.Max(0f, rect.height - top), thickness);
        var left = Mathf.Min(rect.width, thickness);
        var right = Mathf.Min(Mathf.Max(0f, rect.width - left), thickness);
        var middleHeight = Mathf.Max(0f, rect.height - top - bottom);
        if (top > 0f)
            Widgets.DrawBoxSolid(new Rect(rect.x, rect.y, rect.width, top), color);
        if (bottom > 0f)
            Widgets.DrawBoxSolid(new Rect(rect.x, rect.yMax - bottom, rect.width, bottom), color);
        if (middleHeight > 0f && left > 0f)
            Widgets.DrawBoxSolid(new Rect(rect.x, rect.y + top, left, middleHeight), color);
        if (middleHeight > 0f && right > 0f)
            Widgets.DrawBoxSolid(new Rect(rect.xMax - right, rect.y + top, right, middleHeight), color);
    }

    public static void Label(
        Rect rect,
        string text,
        Color color,
        GameFont font = GameFont.Small,
        TextAnchor anchor = TextAnchor.MiddleLeft,
        bool wrap = false
    )
    {
        var oldGuiColor = GUI.color;
        var oldFont = Text.Font;
        var oldAnchor = Text.Anchor;
        var oldWrap = Text.WordWrap;
        try
        {
            GUI.color = oldGuiColor * color;
            Text.Font = font;
            Text.Anchor = anchor;
            Text.WordWrap = wrap;
            GUI.BeginGroup(rect);
            try
            {
                Widgets.Label(new Rect(0f, 0f, rect.width, rect.height), text);
            }
            finally
            {
                GUI.EndGroup();
            }
        }
        finally
        {
            GUI.color = oldGuiColor;
            Text.Font = oldFont;
            Text.Anchor = oldAnchor;
            Text.WordWrap = oldWrap;
        }
    }

    public static bool Button(
        Rect rect,
        string label,
        Color color,
        GameFont font = GameFont.Small,
        TextAnchor anchor = TextAnchor.MiddleCenter
    )
    {
        var oldGuiColor = GUI.color;
        var oldFont = Text.Font;
        var oldAnchor = Text.Anchor;
        var oldWrap = Text.WordWrap;
        try
        {
            GUI.color = oldGuiColor * color;
            Text.Font = font;
            Text.Anchor = anchor;
            Text.WordWrap = false;
            return Widgets.ButtonText(rect, label, true, true, true, anchor);
        }
        finally
        {
            GUI.color = oldGuiColor;
            Text.Font = oldFont;
            Text.Anchor = oldAnchor;
            Text.WordWrap = oldWrap;
        }
    }

    public static void Checkbox(Rect rect, ref bool value)
    {
        Widgets.Checkbox(rect.x, rect.y, ref value, 24f, false);
    }

    public static float Slider(Rect rect, float value, float min, float max)
    {
        return Widgets.HorizontalSlider(rect, value, min, max);
    }
}
