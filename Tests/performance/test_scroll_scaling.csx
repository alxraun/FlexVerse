// parents: @.frostline/graph/m-pytest-performance.xml
#load "../fixtures/benchmark.csx"

using System;
using FlexVerse;
using UnityEngine;

// ScrollView scaling with a fixed visible viewport: 40 and 160 rows share the same
// 620x460 window (about 17 visible rows) and are compared against Vanilla at scroll 72.

const string Scenario = "performance/test_scroll_scaling.csx";
const float RowHeight = 24f;
const float InitialScroll = 72f;
const float Width = 620f;
const float Height = 460f;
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
string RowText(int i) => $"Scroll scaling row {i:D3}";

Bench.BeginScenario(Scenario);

BenchScene CreateVanilla(int count)
{
    var state = new Vector2(0f, InitialScroll);
    var scene = new BenchScene { Name = $"scroll-scaling-{count}-vanilla", Width = Width, Height = Height };
    scene.Render = (rect, info) =>
    {
        BenchDraw.Background(rect, Background);
        var contentRect = new Rect(0f, 0f, rect.width, count * RowHeight);
        Widgets.BeginScrollView(rect, ref state, contentRect, false);
        try
        {
            for (var i = 0; i < count; i++)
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
        info.Calls = count + 1;
    };
    return scene;
}

BenchScene CreateFlex(int count)
{
    var key = $"bench:scroll-scaling-{count}:{Guid.NewGuid():N}";
    var rows = new WidgetList();
    for (var i = 0; i < count; i++)
    {
        rows.Add(new View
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
        });
    }
    var scroll = new BenchScrollView
    {
        Key = "scroll",
        Width = 100f.Percent(),
        Height = 100f.Percent(),
        ScrollHorizontal = false,
        ScrollVertical = true,
        WheelStep = 40f,
        BackgroundColor = Background,
        Children = rows,
    };
    var scene = new BenchScene { Name = $"scroll-scaling-{count}-flexverse", Width = Width, Height = Height };
    scene.OnReady = () =>
    {
        var engine = FVUI.GetEngine(key);
        Assert.NotNull(engine, "scroll scaling engine missing");
        Assert.Equal(count * 2 + 1, engine.GetLayoutResults().Count, "scroll scaling layout count");
        Bench.AssertRootRect(engine, new Rect(0f, 0f, ContentWidth, ContentHeight), 0.75f, "scroll scaling root");
        Bench.AssertRect(engine, "row-0", new Rect(0f, 0f, ContentWidth, RowHeight), 0.75f, "scroll scaling first row");
        Bench.AssertRect(engine, $"row-{count - 1}", new Rect(0f, (count - 1) * RowHeight, ContentWidth, RowHeight), 0.75f, "scroll scaling last row");
        var prop = engine.GetRoot().GetProperty("ScrollPosition");
        Assert.NotNull(prop, "scroll scaling position ref missing");
        prop.Set(new StaticBehavior<Vector2> { Target = new Vector2(0f, InitialScroll) });
    };
    scene.Render = (rect, info) =>
    {
        FVUI.Render(key, rect, scroll);
        var engine = FVUI.GetEngine(key);
        info.DidLayout = engine.DidLayoutCalculationHappenThisCycle;
        info.Calls = count + 1;
    };
    scene.DisposeAction = () => FVUI.Release(key);
    return scene;
}

foreach (var count in new[] { 40, 160 })
{
    var vanillaHost = await Bench.Open(CreateVanilla(count), $"scroll-scaling-{count}-vanilla");
    var vanillaShot = await vanillaHost.Shot("initial");
    Bench.Close(vanillaHost);
    var flexHost = await Bench.Open(CreateFlex(count), $"scroll-scaling-{count}-flexverse");
    var flexShot = await flexHost.Shot("initial");
    Bench.Close(flexHost);
    Bench.AssertScreenshotsEqual(vanillaShot, flexShot, $"scroll scaling n={count}");
    Bench.Check("scroll_scaling", count, "semantic-equivalence", "verified", 2);
}

foreach (var count in new[] { 40, 160 })
{
    var scope = "UI pass: fixed 620x460 viewport (~17 visible rows) scrolling a list of keyed rows (vanilla Widgets.BeginScrollView vs FVUI.Render ScrollView); frame: full game frame";
    await Bench.Measure($"scroll-scaling:{count}:baseline", Scenario, "scroll_scaling", "comparison", "baseline", "vanilla", count, scope,
        () => CreateVanilla(count), notes: $"{count} rows in native Widgets.BeginScrollView with fixed visible range");
    await Bench.Measure($"scroll-scaling:{count}:active", Scenario, "scroll_scaling", "comparison", "active", "flexverse", count, scope,
        () => CreateFlex(count), notes: $"{count} keyed rows in FlexVerse ScrollView with fixed visible range");
    Bench.Check("scroll_scaling", count, "workload", "verified", 0);
}
