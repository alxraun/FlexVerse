// parents: @.frostline/graph/m-pytest-performance.xml
#load "../fixtures/benchmark.csx"

using System;
using FlexVerse;
using UnityEngine;

const string Scenario = "performance/test_scrollable_list.csx";
const int Count = 80;
const float RowHeight = 24f;
const float InitialScroll = 72f;
const float Width = 620f;
const float Height = 460f;
const string Scope =
    "UI pass: DoWindowContents scrollable list (vanilla Widgets.BeginScrollView rows vs FVUI.Render ScrollView with keyed rows); frame: full game frame";
const float ContentWidth = Width - 36f;
const float ContentHeight = Height - 36f;

var Background = new Color(0.07f, 0.08f, 0.11f, 1f);
var TextColor = new Color(0.95f, 0.96f, 0.98f, 1f);
var Palette = new[]
{
    new Color(0.15f, 0.19f, 0.26f, 1f),
    new Color(0.12f, 0.15f, 0.21f, 1f),
    new Color(0.17f, 0.21f, 0.27f, 1f),
};

string RowText(int i) => $"Scrollable row {i:D3} · stable content for visible-range equivalence";

Bench.BeginScenario(Scenario);

BenchScene CreateVanilla(ScrollListState state)
{
    state.Value = new Vector2(0f, InitialScroll);
    var scene = new BenchScene { Name = "scrollable-list-vanilla", Width = Width, Height = Height };
    scene.Render = (rect, info) =>
    {
        RecordingScrollState.Observe(Event.current, state);
        BenchDraw.Background(rect, Background);
        var contentRect = new Rect(0f, 0f, rect.width, Count * RowHeight);
        Widgets.BeginScrollView(rect, ref state.Value, contentRect, false);
        try
        {
            for (var i = 0; i < Count; i++)
            {
                var rowRect = new Rect(0f, i * RowHeight, rect.width, RowHeight);
                BenchDraw.Background(rowRect, Palette[i % Palette.Length]);
                BenchDraw.Label(rowRect, RowText(i), TextColor, GameFont.Small, TextAnchor.MiddleLeft);
            }
        }
        finally
        {
            Widgets.EndScrollView();
        }
        info.Calls = Count + 1;
    };
    return scene;
}

string flexKey = null;
ScrollListState flexState = new ScrollListState();
BenchScene CreateFlex()
{
    var key = $"bench:scrollable-list:{Guid.NewGuid():N}";
    flexKey = key;
    var rows = new WidgetList();
    for (var i = 0; i < Count; i++)
    {
        rows.Add(
            new View
            {
                Key = $"row-{i}",
                Width = 100f.Percent(),
                Height = RowHeight.Point(),
                FlexShrink = 0f,
                BackgroundColor = Palette[i % Palette.Length],
                Children = new WidgetList
                {
                    new Label
                    {
                        Key = $"row-text-{i}",
                        Content = RowText(i),
                        Width = 100f.Percent(),
                        Height = 100f.Percent(),
                        TextWrap = false,
                        Font = GameFont.Small,
                        TextAlign = TextAnchor.MiddleLeft,
                        Color = TextColor,
                    },
                },
            }
        );
    }
    var scroll = new BenchScrollView
    {
        Key = "scroll",
        Width = 100f.Percent(),
        Height = 100f.Percent(),
        ScrollHorizontal = false,
        ScrollVertical = true,
        // Waylith's native GUI.BeginScrollView scrolls 40 px per raw wheel delta unit
        // (measured from real RWH.Mouse.Scroll input in the scenario). The product
        // default WheelStep is 42 and is recorded separately by
        // Tests/widgets/scrollview/test_scrollview_wheel_step.csx.
        WheelStep = 40f,
        BackgroundColor = Background,
        Children = rows,
    };
    var scene = new BenchScene { Name = "scrollable-list-flex", Width = Width, Height = Height };
    var state = new ScrollListState();
    flexState = state;
    scene.OnReady = () =>
    {
        var engine = FVUI.GetEngine(key);
        Assert.NotNull(engine, "scrollable list engine missing");
        Assert.Equal(Count * 2 + 1, engine.GetLayoutResults().Count, "scrollable layout count");
        Bench.AssertRootRect(engine, new Rect(0f, 0f, ContentWidth, ContentHeight), 0.75f, "scroll root");
        Bench.AssertRect(engine, "row-0", new Rect(0f, 0f, ContentWidth, RowHeight), 0.75f, "scroll first row");
        Bench.AssertRect(engine, "row-text-0", new Rect(0f, 0f, ContentWidth, RowHeight), 0.75f, "scroll first label");
        Bench.AssertRect(
            engine,
            $"row-{Count - 1}",
            new Rect(0f, (Count - 1) * RowHeight, ContentWidth, RowHeight),
            0.75f,
            "scroll last row"
        );
        var prop = engine.GetRoot().GetProperty("ScrollPosition");
        Assert.NotNull(prop, "scroll view root position ref missing");
        state.Ref = prop;
        prop.Set(new StaticBehavior<Vector2> { Target = new Vector2(0f, InitialScroll) });
    };
    scene.Render = (rect, info) =>
    {
        RecordingScrollState.Observe(Event.current, flexState);
        FVUI.Render(key, rect, scroll);
        var engine = FVUI.GetEngine(key);
        info.DidLayout = engine.DidLayoutCalculationHappenThisCycle;
        info.Calls = Count + 1;
    };
    scene.DisposeAction = () => FVUI.Release(key);
    return scene;
}

var vanillaState = new ScrollListState();
var vanillaScene = CreateVanilla(vanillaState);
var vanillaHost = await Bench.Open(vanillaScene, "scrollable-list-vanilla");
var vanillaInitial = await vanillaHost.Shot("initial");
vanillaState.ResetInput();
var vanillaTopLeft = vanillaState.Get();
var scrollPoint = vanillaHost.PixelPoint(ContentWidth * 0.5f, ContentHeight * 0.5f);
await Rwh.Mouse.Move(scrollPoint.X, scrollPoint.Y);
await Rwh.WaitFrames(1);
await Rwh.Mouse.Scroll(2);
await Rwh.WaitFrames(3);
await Rwh.Mouse.Move(1, 1);
await Rwh.WaitFrames(2);
Assert.True((vanillaState.Get() - vanillaTopLeft).sqrMagnitude > 0.5f, "vanilla list did not scroll");
var vanillaAfter = await vanillaHost.Shot("scrolled");
Bench.Close(vanillaHost);

var flexScene = CreateFlex();
var flexHost = await Bench.Open(flexScene, "scrollable-list-flex");
var flexInitial = await flexHost.Shot("initial");
flexState.ResetInput();
var flexTopLeft = flexState.Get();
Bench.AssertApprox(InitialScroll, flexTopLeft.y, 0.75f, "flex initial scroll");
var flexScrollPoint = flexHost.PixelPoint(ContentWidth * 0.5f, ContentHeight * 0.5f);
await Rwh.Mouse.Move(flexScrollPoint.X, flexScrollPoint.Y);
await Rwh.WaitFrames(1);
await Rwh.Mouse.Scroll(2);
await Rwh.WaitFrames(3);
await Rwh.Mouse.Move(1, 1);
await Rwh.WaitFrames(2);
var flexAfterScroll = flexState.Get();
Assert.True((flexAfterScroll - flexTopLeft).sqrMagnitude > 0.5f, "flex list did not scroll");
Assert.Equal(vanillaState.WheelEvents, flexState.WheelEvents, "scroll wheel event count");
Assert.True(
    vanillaState.WheelEvents > 0 && vanillaState.WheelDeltaY != 0f,
    "scroll wheel events must be observed by the scenario"
);
Bench.AssertApprox(vanillaState.WheelDeltaY, flexState.WheelDeltaY, 0.001f, "scroll wheel delta equivalence");
Bench.AssertApprox(
    vanillaState.Get().y - InitialScroll,
    vanillaState.WheelDeltaY * 40f,
    1f,
    $"vanilla wheel semantics (events {vanillaState.WheelEvents}, delta {vanillaState.WheelDeltaY})"
);
Bench.AssertApprox(vanillaState.Get().x, flexAfterScroll.x, 1f, "scroll x equivalence");
Bench.AssertApprox(
    vanillaState.Get().y,
    flexAfterScroll.y,
    1f,
    $"scroll y equivalence (wheel events {vanillaState.WheelEvents}, delta {vanillaState.WheelDeltaY}, vanilla {vanillaState.Get()}, flex {flexAfterScroll})"
);
var flexAfter = await flexHost.Shot("scrolled");
Bench.Close(flexHost);

Bench.AssertScreenshotsEqual(vanillaInitial, flexInitial, "scrollable list initial");
Bench.AssertScreenshotsEqual(vanillaAfter, flexAfter, "scrollable list scrolled");
Bench.Check("scrollable_list", Count, "semantic-equivalence", "verified", 4);

await Bench.Measure(
    "scrollable-list:80:baseline",
    Scenario,
    "scrollable_list",
    "comparison",
    "baseline",
    "vanilla",
    Count,
    Scope,
    () => CreateVanilla(new ScrollListState()),
    notes: "80 rows in native Widgets.BeginScrollView at fixed visible range"
);
await Bench.Measure(
    "scrollable-list:80:active",
    Scenario,
    "scrollable_list",
    "comparison",
    "active",
    "flexverse",
    Count,
    Scope,
    CreateFlex,
    notes: "80 keyed View/Label rows in FlexVerse ScrollView at fixed visible range"
);

sealed class ScrollListState
{
    public Vector2 Value;
    public IPropertyRef Ref;
    public int WheelEvents;
    public float WheelDeltaY;
    public Vector2 Get() => Ref != null ? ((Behavior<Vector2>)Ref.Get()).Value : Value;
    public void ResetInput()
    {
        WheelEvents = 0;
        WheelDeltaY = 0f;
    }
}

static class RecordingScrollState
{
    public static void Observe(Event current, ScrollListState state)
    {
        if (current != null && current.type == EventType.ScrollWheel)
        {
            state.WheelEvents++;
            state.WheelDeltaY += current.delta.y;
        }
    }
}
