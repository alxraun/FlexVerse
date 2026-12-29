// parents: @.frostline/graph/m-pytest-performance.xml
#load "../fixtures/benchmark.csx"

using System;
using FlexVerse;
using UnityEngine;

const string Scenario = "performance/test_resizable_window.csx";
const int Size = 2;
const float Width = 520f;
const float Height = 420f;
const float LargeWidth = 680f;
const float LargeHeight = 500f;
const string Scope =
    "UI pass: DoWindowContents resizable panel relayout/draw (vanilla rect math vs FVUI.Render scrub/relayout); frame: full game frame";
var SmallSize = new Vector2(Width, Height);
var LargeSize = new Vector2(LargeWidth, LargeHeight);
var Background = new Color(0.07f, 0.08f, 0.11f, 1f);
var TextColor = new Color(0.95f, 0.96f, 0.98f, 1f);
var MutedColor = new Color(0.70f, 0.75f, 0.82f, 1f);
var SidebarColor = new Color(0.16f, 0.24f, 0.34f, 1f);
var ContentColor = new Color(0.24f, 0.18f, 0.30f, 1f);

Bench.BeginScenario(Scenario);

BenchScene CreateVanilla(SizeState state, bool animated)
{
    var scene = new BenchScene
    {
        Name = "resizable-window-vanilla",
        Width = Width,
        Height = Height,
        Resizeable = true,
        SizeForFrame = animated
            ? new Func<int, Vector2>(tick => tick % 2 == 0 ? SmallSize : LargeSize)
            : new Func<int, Vector2>(_ => state.Size),
    };
    scene.Render = (rect, info) =>
    {
        BenchDraw.Background(rect, Background);
        const float pad = 16f;
        var innerWidth = rect.width - pad * 2f;
        var innerHeight = rect.height - pad * 2f;
        BenchDraw.Label(new Rect(pad, pad, innerWidth, 28f), "Resizable panel", TextColor, GameFont.Medium, TextAnchor.MiddleLeft);
        BenchDraw.Label(new Rect(pad, pad + 28f, innerWidth, 20f), $"{rect.width:0} × {rect.height:0}", MutedColor, GameFont.Small, TextAnchor.MiddleLeft);

        var bodyY = pad + 28f + 20f + 12f;
        var footerHeight = 24f;
        var footerY = rect.height - pad - footerHeight;
        var bodyHeight = footerY - 12f - bodyY;
        var sidebar = new Rect(pad, bodyY, 160f, bodyHeight);
        var content = new Rect(pad + 160f + 8f, bodyY, innerWidth - 168f, bodyHeight);
        BenchDraw.Background(sidebar, SidebarColor);
        BenchDraw.Label(new Rect(sidebar.x + 8f, sidebar.y + 8f, sidebar.width - 16f, sidebar.height - 16f), "Sidebar", TextColor, GameFont.Small, TextAnchor.MiddleLeft);
        BenchDraw.Background(content, ContentColor);
        BenchDraw.Label(new Rect(content.x + 8f, content.y + 8f, content.width - 16f, content.height - 16f), "Responsive content area", TextColor, GameFont.Small, TextAnchor.MiddleLeft);
        BenchDraw.Label(new Rect(pad, footerY, innerWidth, footerHeight), "Drag the window edge to resize", MutedColor, GameFont.Small, TextAnchor.MiddleLeft);
        info.Calls = 5;
    };
    return scene;
}

string flexKey = null;
BenchScene CreateFlex(SizeState state, bool animated)
{
    var key = $"bench:resizable-window:{Guid.NewGuid():N}";
    flexKey = key;
    var sizeText = new StaticBehavior<string> { Target = $"{Width - 36f:0} × {Height - 36f:0}" };
    var root = new View
    {
        Key = "root",
        Width = 100f.Percent(),
        Height = 100f.Percent(),
        PaddingAll = 16f.Point(),
        FlexDirection = FlexDirections.Column,
        AlignItems = Align.Stretch,
        BackgroundColor = Background,
        Children = new WidgetList
        {
            new Label
            {
                Key = "title",
                Content = "Resizable panel",
                Width = 100f.Percent(),
                Height = 28f.Point(),
                TextWrap = false,
                Font = GameFont.Medium,
                TextAlign = TextAnchor.MiddleLeft,
                Color = TextColor,
            },
            new Label
            {
                Key = "size",
                Content = sizeText,
                Width = 100f.Percent(),
                Height = 20f.Point(),
                TextWrap = false,
                Font = GameFont.Small,
                TextAlign = TextAnchor.MiddleLeft,
                Color = MutedColor,
            },
            new View
            {
                Key = "body",
                Width = 100f.Percent(),
                FlexGrow = 1f,
                FlexBasis = 0f.Point(),
                MinHeight = 0f.Point(),
                MarginTop = 12f.Point(),
                FlexDirection = FlexDirections.Row,
                AlignItems = Align.Stretch,
                Children = new WidgetList
                {
                    new View
                    {
                        Key = "sidebar",
                        Width = 160f.Point(),
                        BackgroundColor = SidebarColor,
                        Children = new WidgetList
                        {
                            new Label
                            {
                                Key = "sidebar-text",
                                Content = "Sidebar",
                                Width = 100f.Percent(),
                                Height = 100f.Percent(),
                                PaddingAll = 8f.Point(),
                                TextWrap = false,
                                Font = GameFont.Small,
                                TextAlign = TextAnchor.MiddleLeft,
                                Color = TextColor,
                            },
                        },
                    },
                    new View
                    {
                        Key = "content",
                        FlexGrow = 1f,
                        FlexBasis = 0f.Point(),
                        MinWidth = 0f.Point(),
                        MarginLeft = 8f.Point(),
                        BackgroundColor = ContentColor,
                        Children = new WidgetList
                        {
                            new Label
                            {
                                Key = "content-text",
                                Content = "Responsive content area",
                                Width = 100f.Percent(),
                                Height = 100f.Percent(),
                                PaddingAll = 8f.Point(),
                                TextWrap = false,
                                Font = GameFont.Small,
                                TextAlign = TextAnchor.MiddleLeft,
                                Color = TextColor,
                            },
                        },
                    },
                },
            },
            new Label
            {
                Key = "footer",
                Content = "Drag the window edge to resize",
                Width = 100f.Percent(),
                Height = 24f.Point(),
                MarginTop = 12f.Point(),
                TextWrap = false,
                Font = GameFont.Small,
                TextAlign = TextAnchor.MiddleLeft,
                Color = MutedColor,
            },
        },
    };
    var scene = new BenchScene
    {
        Name = "resizable-window-flex",
        Width = Width,
        Height = Height,
        Resizeable = true,
        SizeForFrame = animated
            ? new Func<int, Vector2>(tick => tick % 2 == 0 ? SmallSize : LargeSize)
            : new Func<int, Vector2>(_ => state.Size),
    };
    void ValidateGeometry(float contentWidth, float contentHeight)
    {
        var engine = FVUI.GetEngine(key);
        Assert.NotNull(engine, "resizable engine missing");
        Assert.Equal(9, engine.GetLayoutResults().Count, "resizable layout count");
        var innerWidth = contentWidth - 32f;
        var innerHeight = contentHeight - 32f;
        var bodyY = 16f + 28f + 20f + 12f;
        var footerY = contentHeight - 16f - 24f;
        var bodyHeight = footerY - 12f - bodyY;
        Bench.AssertRootRect(engine, new Rect(0f, 0f, contentWidth, contentHeight), 0.75f, "resize root");
        Bench.AssertRect(engine, "title", new Rect(16f, 16f, innerWidth, 28f), 0.75f, "resize title");
        Bench.AssertRect(engine, "size", new Rect(16f, 44f, innerWidth, 20f), 0.75f, "resize size label");
        Bench.AssertRect(engine, "body", new Rect(16f, bodyY, innerWidth, bodyHeight), 0.75f, "resize body");
        Bench.AssertRect(engine, "sidebar", new Rect(16f, bodyY, 160f, bodyHeight), 0.75f, "resize sidebar");
        Bench.AssertRect(engine, "content", new Rect(184f, bodyY, innerWidth - 168f, bodyHeight), 0.75f, "resize content");
        Bench.AssertRect(engine, "footer", new Rect(16f, footerY, innerWidth, 24f), 0.75f, "resize footer");
    }
    if (!animated)
        scene.OnReady = () => ValidateGeometry(Width - 36f, Height - 36f);
    scene.Render = (rect, info) =>
    {
        sizeText.Target = $"{rect.width:0} × {rect.height:0}";
        FVUI.Render(key, rect, root);
        var engine = FVUI.GetEngine(key);
        info.DidLayout = engine.DidLayoutCalculationHappenThisCycle;
        info.Calls = 5;
    };
    scene.DisposeAction = () =>
    {
        FVUI.Release(key);
        sizeText.Reset();
    };
    return scene;
}

var vanillaState = new SizeState { Size = SmallSize };
var vanillaScene = CreateVanilla(vanillaState, false);
var vanillaHost = await Bench.Open(vanillaScene, "resizable-window-vanilla");
var vanillaSmall = await vanillaHost.Shot("small");
Bench.AssertApprox(Width - 36f, vanillaHost.ContentRect.width, 1f, "vanilla small width");
Bench.AssertApprox(Height - 36f, vanillaHost.ContentRect.height, 1f, "vanilla small height");
vanillaState.Size = LargeSize;
await Rwh.WaitFrames(4);
Bench.AssertApprox(LargeWidth - 36f, vanillaHost.ContentRect.width, 1f, "vanilla large width");
Bench.AssertApprox(LargeHeight - 36f, vanillaHost.ContentRect.height, 1f, "vanilla large height");
var vanillaLarge = await vanillaHost.Shot("large");
Bench.Close(vanillaHost);

var flexState = new SizeState { Size = SmallSize };
var flexScene = CreateFlex(flexState, false);
var flexHost = await Bench.Open(flexScene, "resizable-window-flex");
var flexSmall = await flexHost.Shot("small");
flexState.Size = LargeSize;
await Rwh.WaitFrames(4);
Bench.AssertApprox(LargeWidth - 36f, flexHost.ContentRect.width, 1f, "flex large width");
Bench.AssertApprox(LargeHeight - 36f, flexHost.ContentRect.height, 1f, "flex large height");
var flexEngine = FVUI.GetEngine(flexKey);
Bench.AssertRootRect(flexEngine, new Rect(0f, 0f, LargeWidth - 36f, LargeHeight - 36f), 0.75f, "resize flex large root");
var flexLarge = await flexHost.Shot("large");
Bench.Close(flexHost);

Bench.AssertScreenshotsEqual(vanillaSmall, flexSmall, "resizable window small");
Bench.AssertScreenshotsEqual(vanillaLarge, flexLarge, "resizable window large");
Bench.Check("resizable_window", Size, "semantic-equivalence", "verified", 4);

await Bench.Measure(
    "resizable-window:2:baseline",
    Scenario,
    "resizable_window",
    "comparison",
    "baseline",
    "vanilla",
    Size,
    Scope,
    () => CreateVanilla(new SizeState { Size = SmallSize }, true),
    notes: "520x420 alternate 680x500 every frame using direct rectangle layout math"
);
await Bench.Measure(
    "resizable-window:2:active",
    Scenario,
    "resizable_window",
    "comparison",
    "active",
    "flexverse",
    Size,
    Scope,
    () => CreateFlex(new SizeState { Size = SmallSize }, true),
    notes: "520x420 alternate 680x500 every frame using FlexVerse layout relayout"
);

sealed class SizeState
{
    public Vector2 Size;
}
