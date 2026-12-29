// parents: @.frostline/graph/m-pytest-widgets.xml
#load "../lib/assert.csx"

using System;
using System.Linq;
using System.Threading.Tasks;
using FlexVerse;
using UnityEngine;
using Verse;

/// Multi-frame Verse window that hosts a directly declared FlexVerse widget tree.
class WidgetHostWindow : Window
{
    public const float ChromeMargin = 18f;

    readonly Vector2 _size;

    public WidgetHostWindow(string engineKey, Widget root, Vector2 size)
    {
        EngineKey = engineKey;
        Root = root;
        _size = size;

        doCloseX = false;
        closeOnAccept = false;
        closeOnCancel = false;
        resizeable = false;
        draggable = false;
        absorbInputAroundWindow = false;
        drawShadow = false;
        focusWhenOpened = true;
        optionalTitle = null;
    }

    public string EngineKey { get; }
    public Widget Root { get; }
    public int Repaints { get; private set; }
    public Rect ContentRect { get; private set; }
    public override Vector2 InitialSize => _size;

    public override void DoWindowContents(Rect inRect)
    {
        ContentRect = inRect;
        FVUI.Render(EngineKey, inRect, Root);
        if (Event.current != null && Event.current.type == EventType.Repaint)
            Repaints++;
    }
}

/// Live handle to one widget scenario: engine lookup, real input, repaint waits,
/// deterministic layout assertions and cropped state screenshots.
class WidgetHost
{
    const int MaxWaitFrames = 120;

    readonly string _widget;
    readonly string _scenario;
    readonly string _key;
    readonly WidgetHostWindow _window;
    bool _closed;

    public WidgetHost(string widget, string scenario, string key, WidgetHostWindow window)
    {
        _widget = widget;
        _scenario = scenario;
        _key = key;
        _window = window;
    }

    public WidgetEngine Engine => FVUI.GetEngine(_key);
    public Widget Root => _window.Root;
    public Rect ContentRect => _window.ContentRect;
    public int Repaints => _window.Repaints;

    public Widget Instance(string key)
    {
        var engine = Engine;
        Assert.NotNull(engine, "widget engine is not registered");
        var widget = engine.GetInstanceByKey(key);
        Assert.NotNull(widget, $"widget instance '{key}' is not mounted in {_widget}/{_scenario}");
        return widget;
    }

    public T Instance<T>(string key)
        where T : Widget
    {
        var widget = Instance(key);
        Assert.True(
            widget is T,
            $"widget instance '{key}' is {widget.GetType().Name}, expected {typeof(T).Name}"
        );
        return (T)widget;
    }

    public Rect LayoutRect(Widget widget)
    {
        var engine = Engine;
        Assert.NotNull(engine, "widget engine is not registered");
        Assert.True(
            engine.GetLayoutResults().TryGetValue(widget, out var rect),
            $"widget {widget} has no published layout rect"
        );
        return rect;
    }

    public async Task WaitRepaints(int count = 1)
    {
        Assert.True(count > 0, "repaint count must be positive");
        var start = _window.Repaints;
        var target = start + count;
        for (var frame = 0; frame < MaxWaitFrames && _window.Repaints < target; frame++)
            await Rwh.WaitFrames(1);
        Assert.True(
            _window.Repaints >= target,
            $"expected {count} repaint(s) for {_widget}/{_scenario}, saw {_window.Repaints - start}"
        );
    }

    public async Task Click(
        Widget target,
        float u = 0.5f,
        float v = 0.5f,
        MouseButton button = MouseButton.Left
    )
    {
        var (x, y) = PixelPoint(target, u, v);
        await Rwh.Mouse.Click(x, y, button);
        await WaitRepaints(2);
    }

    public Task Click(
        string key,
        float u = 0.5f,
        float v = 0.5f,
        MouseButton button = MouseButton.Left
    ) => Click(Instance(key), u, v, button);

    public async Task Drag(
        Widget target,
        Vector2 from,
        Vector2 to,
        MouseButton button = MouseButton.Left
    )
    {
        var (x1, y1) = PixelPoint(target, from.x, from.y);
        var (x2, y2) = PixelPoint(target, to.x, to.y);
        await Rwh.Mouse.Drag(x1, y1, x2, y2, button);
        await WaitRepaints(2);
    }

    public Task Drag(
        string key,
        Vector2 from,
        Vector2 to,
        MouseButton button = MouseButton.Left
    ) => Drag(Instance(key), from, to, button);

    public async Task Scroll(Widget target, float u, float v, int steps)
    {
        var (x, y) = PixelPoint(target, u, v);
        await Rwh.Mouse.Move(x, y);
        await WaitRepaints(1);
        await Rwh.Mouse.Scroll(steps);
        await WaitRepaints(2);
    }

    public Task Scroll(string key, float u, float v, int steps) =>
        Scroll(Instance(key), u, v, steps);

    public async Task Type(string text)
    {
        await Rwh.Keyboard.Type(text);
        await WaitRepaints(2);
    }

    public async Task Press(params KeyCode[] keys)
    {
        await Rwh.Keyboard.Press(keys);
        await WaitRepaints(2);
    }

    public async Task<string> Shot(string state)
    {
        Assert.True(!string.IsNullOrWhiteSpace(state), "screenshot state is required");
        Assert.True(
            state.All(c => char.IsLetterOrDigit(c) || c == '_' || c == '-'),
            $"screenshot state '{state}' may only contain letters, digits, '_' and '-'"
        );
        await WaitRepaints(2);
        var (x, y, width, height) = ContentPixels();
        var fileName = $"{_widget}__{_scenario}__{state}.png";
        var path = await Rwh.Screen.Screenshot(x, y, width, height, fileName);
        Console.WriteLine($"screenshot {_widget}/{_scenario}/{state}: {path}");
        return path;
    }

    public void Close()
    {
        if (_closed)
            return;
        _closed = true;
        if (_window != null && Find.WindowStack.IsOpen(_window))
            Find.WindowStack.TryRemove(_window, doCloseSound: false);
        FVUI.Release(_key);
    }

    (int X, int Y) PixelPoint(Widget target, float u, float v)
    {
        var engine = Engine;
        Assert.NotNull(engine, "widget engine is not registered");
        var rect = LayoutRect(target);
        Assert.True(rect.width > 0f && rect.height > 0f, $"widget {target} has an empty rect");
        var local = new Vector2(rect.width * u, rect.height * v);
        var contentPoint = engine.TransformService.ToScreen(target, local);
        var guiPoint = new Vector2(
            _window.windowRect.x + WidgetHostWindow.ChromeMargin + contentPoint.x,
            _window.windowRect.y + WidgetHostWindow.ChromeMargin + contentPoint.y
        );
        var scale = Prefs.UIScale;
        var (frameWidth, frameHeight) = Rwh.Screen.Resolution;
        var x = (int)Math.Round(guiPoint.x * scale);
        var y = (int)Math.Round(guiPoint.y * scale);
        Assert.True(
            x >= 0 && x < frameWidth && y >= 0 && y < frameHeight,
            $"point ({x},{y}) for {target} is outside the {frameWidth}x{frameHeight} frame"
        );
        return (x, y);
    }

    (int X, int Y, int Width, int Height) ContentPixels()
    {
        var scale = Prefs.UIScale;
        var (frameWidth, frameHeight) = Rwh.Screen.Resolution;
        var guiWidth = _window.windowRect.width - WidgetHostWindow.ChromeMargin * 2f;
        var guiHeight = _window.windowRect.height - WidgetHostWindow.ChromeMargin * 2f;
        Assert.True(
            guiWidth > 0f && guiHeight > 0f,
            "widget window content area has no positive size"
        );
        var x = (int)Math.Round(
            (_window.windowRect.x + WidgetHostWindow.ChromeMargin) * scale
        );
        var y = (int)Math.Round(
            (_window.windowRect.y + WidgetHostWindow.ChromeMargin) * scale
        );
        var width = (int)Math.Round(guiWidth * scale);
        var height = (int)Math.Round(guiHeight * scale);
        x = Math.Clamp(x, 0, Math.Max(0, frameWidth - 1));
        y = Math.Clamp(y, 0, Math.Max(0, frameHeight - 1));
        width = Math.Clamp(width, 1, frameWidth - x);
        height = Math.Clamp(height, 1, frameHeight - y);
        return (x, y, width, height);
    }
}

/// ScrollView subclass exposing its protected state without Widget.GetProperty.
class InspectableScrollView : ScrollView
{
    public Behavior<Vector2> Position => ScrollPosition;
    public void SetPosition(Behavior<Vector2> position) => ScrollPosition = position;
}

/// Image subclass exposing its protected resolved-texture state without Widget.GetProperty.
class InspectableImage : Image
{
    public Behavior<Texture2D> Resolved => ResolvedTexture;
}

static class WidgetWindow
{
    public static async Task<WidgetHost> Open(
        string widget,
        string scenario,
        Widget root,
        float width = 420f,
        float height = 260f
    )
    {
        Assert.NotNull(root, "root widget is required");
        Assert.NotNull(root.Key, "root widget must declare a Key");
        Assert.True(width > WidgetHostWindow.ChromeMargin * 2f, "window width is too small");
        Assert.True(height > WidgetHostWindow.ChromeMargin * 2f, "window height is too small");

        while (
            Find.WindowStack.TryRemoveAssignableFromType(
                typeof(Dialog_MessageBox),
                doCloseSound: false
            )
        ) { }

        var key = $"widgets:{widget}:{scenario}:{Guid.NewGuid():N}";
        var window = new WidgetHostWindow(key, root, new Vector2(width, height));
        var host = new WidgetHost(widget, scenario, key, window);
        Find.WindowStack.Add(window);
        try
        {
            // Park the persistent virtual pointer outside the centered window
            // so initial visuals are not affected by the previous scenario.
            await Rwh.Mouse.Move(1, 1);
            await host.WaitRepaints(2);
            Assert.True(
                Find.WindowStack.IsOpen(window),
                "widget window closed unexpectedly"
            );
            Assert.True(
                Find.WindowStack.GetsInput(window),
                "another open window absorbs input around the widget window"
            );
            Assert.NotNull(host.Engine, "widget engine is not registered");
            return host;
        }
        catch
        {
            host.Close();
            throw;
        }
    }
}
