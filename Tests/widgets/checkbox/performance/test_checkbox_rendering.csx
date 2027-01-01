// parents: @.frostline/graph/m-pytest-widgets.xml, @.frostline/graph/m-pytest-performance.xml
#load "../../../fixtures/benchmark.csx"

using System;
using FlexVerse;
using UnityEngine;
using Verse;

const string Scenario = "widgets/checkbox/performance/test_checkbox_rendering.csx";
const int Count = 30;
const int Columns = 10;
const float Cell = 24f;
const float Gap = 6f;
const float Pad = 16f;
const float Stride = Cell + Gap;
const float Width = Pad * 2f + Columns * Stride + 36f;
const float Height = Pad * 2f + 3 * Stride + 36f;
const float ContentWidth = Width - 36f;
const float ContentHeight = Height - 36f;
var Background = new Color(0.07f, 0.08f, 0.11f, 1f);
bool CheckedFor(int i) => i % 2 == 0;
Rect CellRect(int i) => new Rect(Pad + (i % Columns) * Stride, Pad + (i / Columns) * Stride, Cell, Cell);

Bench.BeginScenario(Scenario);

BenchScene CreateVanilla()
{
    var scene = new BenchScene { Name = "checkbox-vanilla", Width = Width, Height = Height };
    scene.Render = (rect, info) =>
    {
        BenchDraw.Background(rect, Background);
        for (var i = 0; i < Count; i++)
        {
            var checkedState = CheckedFor(i);
            var r = CellRect(i);
            Widgets.Checkbox(r.x, r.y, ref checkedState, Cell, false, false);
        }
        info.Calls = Count + 1;
    };
    return scene;
}

string flexKey = null;
BenchScene CreateFlex()
{
    var key = $"bench:checkbox-rendering:{Guid.NewGuid():N}";
    flexKey = key;
    var children = new WidgetList();
    for (var i = 0; i < Count; i++)
        children.Add(new Checkbox
        {
            Key = $"checkbox-{i}",
            Width = Cell.Point(),
            Height = Cell.Point(),
            MarginRight = Gap.Point(),
            MarginBottom = Gap.Point(),
            Checked = CheckedFor(i),
            Disabled = false,
            Paintable = false,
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
    var scene = new BenchScene { Name = "checkbox-flexverse", Width = Width, Height = Height };
    scene.OnReady = () =>
    {
        var engine = FVUI.GetEngine(key);
        Assert.NotNull(engine, "checkbox rendering engine missing");
        Assert.Equal(Count + 1, engine.GetLayoutResults().Count, "checkbox layout count");
        Bench.AssertRootRect(engine, new Rect(0f, 0f, ContentWidth, ContentHeight), 0.75f, "checkbox root");
        Bench.AssertRect(engine, "checkbox-0", CellRect(0), 0.75f, "checkbox first");
        Bench.AssertRect(engine, $"checkbox-{Count - 1}", CellRect(Count - 1), 0.75f, "checkbox last");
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

var vanilla = await Bench.Open(CreateVanilla(), "checkbox-vanilla");
var vanillaShot = await vanilla.Shot("initial");
Bench.Close(vanilla);
var flex = await Bench.Open(CreateFlex(), "checkbox-flexverse");
var flexShot = await flex.Shot("initial");
Bench.Close(flex);
Bench.AssertScreenshotsEqual(vanillaShot, flexShot, "checkbox rendering initial");
Bench.Check("checkbox_rendering", Count, "semantic-equivalence", "verified", 2);

await Bench.Measure("checkbox-rendering:30:baseline", Scenario, "checkbox_rendering", "comparison", "baseline", "vanilla", Count,
    "UI pass: 30 Widgets.Checkbox controls on fixed grid (vanilla direct vs FVUI.Render Checkbox); frame: full game frame",
    CreateVanilla, notes: "idiomatic Widgets.Checkbox calls on fixed grid");
await Bench.Measure("checkbox-rendering:30:active", Scenario, "checkbox_rendering", "comparison", "active", "flexverse", Count,
    "UI pass: 30 Widgets.Checkbox controls on fixed grid (vanilla direct vs FVUI.Render Checkbox); frame: full game frame",
    CreateFlex, notes: "declarative FlexVerse View wrap layout with Checkbox children");
Bench.Check("checkbox_rendering", Count, "workload", "verified", 0);
