// parents: @.frostline/graph/m-pytest-widgets.xml, @.frostline/graph/m-pytest-performance.xml
#load "../../../fixtures/benchmark.csx"

using System;
using FlexVerse;
using UnityEngine;
using Verse;

const string Scenario = "widgets/horizontalslider/performance/test_horizontalslider_rendering.csx";
const int Count = 30;
const int Columns = 10;
const float CellWidth = 56f;
const float CellHeight = 14f;
const float Gap = 6f;
const float Pad = 16f;
const float StrideX = CellWidth + Gap;
const float StrideY = CellHeight + Gap;
const float Width = Pad * 2f + Columns * StrideX + 36f;
const float Height = Pad * 2f + 3 * StrideY + 36f;
const float ContentWidth = Width - 36f;
const float ContentHeight = Height - 36f;
var Background = new Color(0.07f, 0.08f, 0.11f, 1f);
float ValueFor(int i) => 0.2f + (i % 5) * 0.15f;
Rect CellRect(int i) => new Rect(Pad + (i % Columns) * StrideX, Pad + (i / Columns) * StrideY, CellWidth, CellHeight);

Bench.BeginScenario(Scenario);

BenchScene CreateVanilla()
{
    var scene = new BenchScene { Name = "horizontalslider-vanilla", Width = Width, Height = Height };
    scene.Render = (rect, info) =>
    {
        BenchDraw.Background(rect, Background);
        for (var i = 0; i < Count; i++)
            Widgets.HorizontalSlider(CellRect(i), ValueFor(i), 0f, 1f);
        info.Calls = Count + 1;
    };
    return scene;
}

string flexKey = null;
BenchScene CreateFlex()
{
    var key = $"bench:horizontalslider-rendering:{Guid.NewGuid():N}";
    flexKey = key;
    var children = new WidgetList();
    for (var i = 0; i < Count; i++)
        children.Add(new HorizontalSlider
        {
            Key = $"slider-{i}",
            Width = CellWidth.Point(),
            Height = CellHeight.Point(),
            MarginRight = Gap.Point(),
            MarginBottom = Gap.Point(),
            Value = ValueFor(i),
            MinValue = 0f,
            MaxValue = 1f,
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
    var scene = new BenchScene { Name = "horizontalslider-flexverse", Width = Width, Height = Height };
    scene.OnReady = () =>
    {
        var engine = FVUI.GetEngine(key);
        Assert.NotNull(engine, "slider rendering engine missing");
        Assert.Equal(Count + 1, engine.GetLayoutResults().Count, "slider layout count");
        Bench.AssertRootRect(engine, new Rect(0f, 0f, ContentWidth, ContentHeight), 0.75f, "slider root");
        Bench.AssertRect(engine, "slider-0", CellRect(0), 0.75f, "slider first");
        Bench.AssertRect(engine, $"slider-{Count - 1}", CellRect(Count - 1), 0.75f, "slider last");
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

var vanilla = await Bench.Open(CreateVanilla(), "horizontalslider-vanilla");
var vanillaShot = await vanilla.Shot("initial");
Bench.Close(vanilla);
var flex = await Bench.Open(CreateFlex(), "horizontalslider-flexverse");
var flexShot = await flex.Shot("initial");
Bench.Close(flex);
Bench.AssertScreenshotsEqual(vanillaShot, flexShot, "horizontalslider rendering initial");
Bench.Check("horizontalslider_rendering", Count, "semantic-equivalence", "verified", 2);

await Bench.Measure("horizontalslider-rendering:30:baseline", Scenario, "horizontalslider_rendering", "comparison", "baseline", "vanilla", Count,
    "UI pass: 30 Widgets.HorizontalSlider controls on fixed grid (vanilla direct vs FVUI.Render HorizontalSlider); frame: full game frame",
    CreateVanilla, notes: "idiomatic Widgets.HorizontalSlider calls on fixed grid");
await Bench.Measure("horizontalslider-rendering:30:active", Scenario, "horizontalslider_rendering", "comparison", "active", "flexverse", Count,
    "UI pass: 30 Widgets.HorizontalSlider controls on fixed grid (vanilla direct vs FVUI.Render HorizontalSlider); frame: full game frame",
    CreateFlex, notes: "declarative FlexVerse View wrap layout with HorizontalSlider children");
Bench.Check("horizontalslider_rendering", Count, "workload", "verified", 0);
