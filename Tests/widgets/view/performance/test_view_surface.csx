// parents: @.frostline/graph/m-pytest-widgets.xml, @.frostline/graph/m-pytest-performance.xml
#load "../../../fixtures/benchmark.csx"

using System;
using FlexVerse;
using UnityEngine;

const string Scenario = "widgets/view/performance/test_view_surface.csx";
const int Count = 30;
const int Columns = 10;
const float CellWidth = 56f;
const float CellHeight = 28f;
const float Gap = 6f;
const float Pad = 16f;
const float StrideX = CellWidth + Gap;
const float StrideY = CellHeight + Gap;
const float Width = Pad * 2f + Columns * StrideX + 36f;
const float Height = Pad * 2f + 3 * StrideY + 36f;
const float ContentWidth = Width - 36f;
const float ContentHeight = Height - 36f;
var Background = new Color(0.07f, 0.08f, 0.11f, 1f);
var PanelColor = new Color(0.18f, 0.24f, 0.33f, 1f);
var BorderColor = new Color(0.55f, 0.63f, 0.72f, 1f);
Rect CellRect(int i) => new Rect(Pad + (i % Columns) * StrideX, Pad + (i / Columns) * StrideY, CellWidth, CellHeight);

Bench.BeginScenario(Scenario);

BenchScene CreateVanilla()
{
    var scene = new BenchScene { Name = "view-vanilla", Width = Width, Height = Height };
    scene.Render = (rect, info) =>
    {
        BenchDraw.Background(rect, Background);
        for (var i = 0; i < Count; i++)
        {
            var r = CellRect(i);
            BenchDraw.Background(r, PanelColor);
            BenchDraw.Border(r, BorderColor, 1f);
        }
        info.Calls = Count + 1;
    };
    return scene;
}

string flexKey = null;
BenchScene CreateFlex()
{
    var key = $"bench:view-rendering:{Guid.NewGuid():N}";
    flexKey = key;
    var children = new WidgetList();
    for (var i = 0; i < Count; i++)
        children.Add(new View
        {
            Key = $"panel-{i}",
            Width = CellWidth.Point(),
            Height = CellHeight.Point(),
            MarginRight = Gap.Point(),
            MarginBottom = Gap.Point(),
            BackgroundColor = PanelColor,
            BorderColor = BorderColor,
            BorderAll = 1f.Point(),
        });
    var root = new View
    {
        Key = "root",
        Width = 100f.Percent(),
        Height = 100f.Percent(),
        PaddingAll = Pad.Point(),
        FlexDirection = FlexDirections.Row,
        FlexWrap = Wrap.Wrap,
        AlignContent = Align.FlexStart,
        AlignItems = Align.FlexStart,
        BackgroundColor = Background,
        Children = children,
    };
    var scene = new BenchScene { Name = "view-flexverse", Width = Width, Height = Height };
    scene.OnReady = () =>
    {
        var engine = FVUI.GetEngine(key);
        Assert.NotNull(engine, "view rendering engine missing");
        Assert.Equal(Count + 1, engine.GetLayoutResults().Count, "view layout count");
        Bench.AssertRootRect(engine, new Rect(0f, 0f, ContentWidth, ContentHeight), 0.75f, "view root");
        Bench.AssertRect(engine, "panel-0", CellRect(0), 0.75f, "view first");
        Bench.AssertRect(engine, $"panel-{Count - 1}", CellRect(Count - 1), 0.75f, "view last");
    };
    scene.Render = (rect, info) =>
    {
        FVUI.Render(key, rect, root);
        var engine = FVUI.GetEngine(key);
        info.DidLayout = engine.DidLayoutCalculationHappenThisCycle;
        info.Calls = Count + 1;
    };
    scene.DisposeAction = () => FVUI.Release(key);
    return scene;
}

var vanilla = await Bench.Open(CreateVanilla(), "view-vanilla");
var vanillaShot = await vanilla.Shot("initial");
Bench.Close(vanilla);
var flex = await Bench.Open(CreateFlex(), "view-flexverse");
var flexShot = await flex.Shot("initial");
Bench.Close(flex);
Bench.AssertScreenshotsEqual(vanillaShot, flexShot, "view rendering initial");
Bench.Check("view_rendering", Count, "semantic-equivalence", "verified", 2);

await Bench.Measure("view-rendering:30:baseline", Scenario, "view_rendering", "comparison", "baseline", "vanilla", Count,
    "UI pass: 30 filled panels with 1 px borders on fixed grid (vanilla DrawBoxSolid vs FVUI.Render View); frame: full game frame",
    CreateVanilla, notes: "idiomatic Widgets.DrawBoxSolid background and border calls on fixed grid");
await Bench.Measure("view-rendering:30:active", Scenario, "view_rendering", "comparison", "active", "flexverse", Count,
    "UI pass: 30 filled panels with 1 px borders on fixed grid (vanilla DrawBoxSolid vs FVUI.Render View); frame: full game frame",
    CreateFlex, notes: "declarative FlexVerse View wrap layout with BackgroundColor and BorderAll");
Bench.Check("view_rendering", Count, "workload", "verified", 0);
