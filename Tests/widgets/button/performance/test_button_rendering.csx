// parents: @.frostline/graph/m-pytest-widgets.xml, @.frostline/graph/m-pytest-performance.xml
#load "../../../fixtures/benchmark.csx"

using System;
using FlexVerse;
using UnityEngine;
using Verse;

const string Scenario = "widgets/button/performance/test_button_rendering.csx";
const int Count = 30;
const int Columns = 10;
const float CellWidth = 56f;
const float CellHeight = 24f;
const float Gap = 6f;
const float Pad = 16f;
const float StrideX = CellWidth + Gap;
const float StrideY = CellHeight + Gap;
const float Width = Pad * 2f + Columns * StrideX + 36f;
const float Height = Pad * 2f + 3 * StrideY + 36f;
const float ContentWidth = Width - 36f;
const float ContentHeight = Height - 36f;
var Background = new Color(0.07f, 0.08f, 0.11f, 1f);
var TextColor = new Color(1f, 1f, 1f, 1f);
string LabelText(int i) => $"OK {i:D2}";
Rect CellRect(int i) => new Rect(Pad + (i % Columns) * StrideX, Pad + (i / Columns) * StrideY, CellWidth, CellHeight);

Bench.BeginScenario(Scenario);

BenchScene CreateVanilla()
{
    var scene = new BenchScene { Name = "button-vanilla", Width = Width, Height = Height };
    scene.Render = (rect, info) =>
    {
        BenchDraw.Background(rect, Background);
        var oldColor = GUI.color;
        var oldFont = Text.Font;
        var oldAnchor = Text.Anchor;
        var oldWrap = Text.WordWrap;
        try
        {
            GUI.color = oldColor * TextColor;
            Text.Font = GameFont.Small;
            Text.Anchor = TextAnchor.MiddleCenter;
            Text.WordWrap = false;
            for (var i = 0; i < Count; i++)
                Widgets.ButtonText(CellRect(i), LabelText(i), true, true, false, TextAnchor.MiddleCenter);
        }
        finally
        {
            GUI.color = oldColor;
            Text.Font = oldFont;
            Text.Anchor = oldAnchor;
            Text.WordWrap = oldWrap;
        }
        info.Calls = Count + 1;
    };
    return scene;
}

string flexKey = null;
BenchScene CreateFlex()
{
    var key = $"bench:button-rendering:{Guid.NewGuid():N}";
    flexKey = key;
    var children = new WidgetList();
    for (var i = 0; i < Count; i++)
        children.Add(new Button
        {
            Key = $"button-{i}",
            Label = LabelText(i),
            Width = CellWidth.Point(),
            Height = CellHeight.Point(),
            MarginRight = Gap.Point(),
            MarginBottom = Gap.Point(),
            Font = GameFont.Small,
            TextAlign = TextAnchor.MiddleCenter,
            Color = TextColor,
            DrawButtonBackground = true,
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
    var scene = new BenchScene { Name = "button-flexverse", Width = Width, Height = Height };
    scene.OnReady = () =>
    {
        var engine = FVUI.GetEngine(key);
        Assert.NotNull(engine, "button rendering engine missing");
        Assert.Equal(Count + 1, engine.GetLayoutResults().Count, "button layout count");
        Bench.AssertRootRect(engine, new Rect(0f, 0f, ContentWidth, ContentHeight), 0.75f, "button root");
        Bench.AssertRect(engine, "button-0", CellRect(0), 0.75f, "button first");
        Bench.AssertRect(engine, $"button-{Count - 1}", CellRect(Count - 1), 0.75f, "button last");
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

var vanilla = await Bench.Open(CreateVanilla(), "button-vanilla");
var vanillaShot = await vanilla.Shot("initial");
Bench.Close(vanilla);
var flex = await Bench.Open(CreateFlex(), "button-flexverse");
var flexShot = await flex.Shot("initial");
Bench.Close(flex);
Bench.AssertScreenshotsEqual(vanillaShot, flexShot, "button rendering initial");
Bench.Check("button_rendering", Count, "semantic-equivalence", "verified", 2);

await Bench.Measure("button-rendering:30:baseline", Scenario, "button_rendering", "comparison", "baseline", "vanilla", Count,
    "UI pass: 30 Widgets.ButtonText buttons on fixed grid (vanilla direct vs FVUI.Render Button); frame: full game frame",
    CreateVanilla, notes: "idiomatic Widgets.ButtonText calls on fixed grid");
await Bench.Measure("button-rendering:30:active", Scenario, "button_rendering", "comparison", "active", "flexverse", Count,
    "UI pass: 30 Widgets.ButtonText buttons on fixed grid (vanilla direct vs FVUI.Render Button); frame: full game frame",
    CreateFlex, notes: "declarative FlexVerse View wrap layout with Button children");
Bench.Check("button_rendering", Count, "workload", "verified", 0);
