// parents: @.frostline/graph/m-pytest-performance.xml
#load "../fixtures/benchmark.csx"

using System;
using FlexVerse;
using UnityEngine;

const string Scenario = "performance/test_static_labels.csx";
const int Count = 24;
const float Width = 560f;
const float Height = 460f;
const float Pad = 16f;
const float CellWidth = 230f;
const float CellHeight = 22f;
const float GapX = 4f;
const float GapY = 4f;
const string Scope =
    "UI pass: DoWindowContents callback drawing static labels (vanilla Widgets.Label vs FVUI.Render static tree); frame: full game frame";

Bench.BeginScenario(Scenario);
static string LabelText(int i) => $"Metric {i:D2}: nominal {(i * 7) % 100}";

BenchScene CreateVanilla()
{
    var scene = new BenchScene { Name = "static-labels-vanilla", Width = Width, Height = Height };
    var clicks = 0;
    scene.Render = (rect, info) =>
    {
        var bg = new Color(0.07f, 0.08f, 0.11f, 1f);
        BenchDraw.Background(rect, bg);
        for (var i = 0; i < Count; i++)
        {
            var col = i % 2;
            var row = i / 2;
            var labelRect = new Rect(
                Pad + col * (CellWidth + GapX),
                Pad + row * (CellHeight + GapY),
                CellWidth,
                CellHeight
            );
            var color = (i % 4 == 0) ? new Color(0.85f, 0.92f, 1f, 1f) : Color.white;
            BenchDraw.Label(labelRect, LabelText(i), color, GameFont.Small, TextAnchor.MiddleLeft, false);
        }
        info.Calls = Count + 1;
        clicks = 0;
    };
    return scene;
}

string flexKey = null;
BenchScene CreateFlex()
{
    var key = $"bench:static-labels:{Guid.NewGuid():N}";
    flexKey = key;
    var labels = new WidgetList();
    for (var i = 0; i < Count; i++)
    {
        labels.Add(
            new Label
            {
                Key = $"label-{i}",
                Content = LabelText(i),
                Width = CellWidth.Point(),
                Height = CellHeight.Point(),
                MarginRight = GapX.Point(),
                MarginBottom = GapY.Point(),
                TextWrap = false,
                TextAlign = TextAnchor.MiddleLeft,
                Font = GameFont.Small,
                Color = (i % 4 == 0) ? new Color(0.85f, 0.92f, 1f, 1f) : Color.white,
            }
        );
    }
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
        BackgroundColor = new Color(0.07f, 0.08f, 0.11f, 1f),
        Children = labels,
    };
    var scene = new BenchScene { Name = "static-labels-flex", Width = Width, Height = Height };
    var contentWidth = Width - 36f;
    scene.OnReady = () =>
    {
        var engine = FVUI.GetEngine(key);
        Assert.NotNull(engine, "static labels engine missing");
        Assert.Equal(Count + 1, engine.GetLayoutResults().Count, "static labels layout count");
        Bench.AssertRootRect(engine, new Rect(0f, 0f, contentWidth, Height - 36f), 0.75f, "static labels root");
        Bench.AssertRect(
            engine,
            "label-0",
            new Rect(Pad, Pad, CellWidth, CellHeight),
            0.75f,
            "static labels first"
        );
        Bench.AssertRect(
            engine,
            $"label-{Count - 1}",
            new Rect(
                Pad + (CellWidth + GapX),
                Pad + ((Count / 2) - 1) * (CellHeight + GapY),
                CellWidth,
                CellHeight
            ),
            0.75f,
            "static labels last"
        );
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

var vanillaScene = CreateVanilla();
var vanillaHost = await Bench.Open(vanillaScene, "static-labels-vanilla");
var vanillaInitial = await vanillaHost.Shot("initial");
var clickPoint = vanillaHost.PixelPoint(Pad + CellWidth * 0.5f, Pad + CellHeight * 0.5f);
await Rwh.Mouse.Click(clickPoint.X, clickPoint.Y);
await Rwh.Mouse.Move(1, 1);
await Rwh.WaitFrames(2);
var vanillaAfter = await vanillaHost.Shot("after_click");
Bench.Close(vanillaHost);

var flexScene = CreateFlex();
var flexHost = await Bench.Open(flexScene, "static-labels-flex");
var flexInitial = await flexHost.Shot("initial");
var flexPoint = flexHost.PixelPoint(Pad + CellWidth * 0.5f, Pad + CellHeight * 0.5f);
await Rwh.Mouse.Click(flexPoint.X, flexPoint.Y);
await Rwh.Mouse.Move(1, 1);
await Rwh.WaitFrames(2);
var flexAfter = await flexHost.Shot("after_click");
Bench.Close(flexHost);

Bench.AssertScreenshotsEqual(vanillaInitial, flexInitial, "static labels initial");
Bench.AssertScreenshotsEqual(vanillaAfter, flexAfter, "static labels after click");
Bench.AssertScreenshotsEqual(vanillaInitial, vanillaAfter, "static labels vanilla stable");
Bench.Check("static_labels", Count, "semantic-equivalence", "verified", 4);

await Bench.Measure(
    "static-labels:24:baseline",
    Scenario,
    "static_labels",
    "comparison",
    "baseline",
    "vanilla",
    Count,
    Scope,
    CreateVanilla,
    notes: "idiomatic direct Widgets.Label calls on fixed grid"
);
await Bench.Measure(
    "static-labels:24:active",
    Scenario,
    "static_labels",
    "comparison",
    "active",
    "flexverse",
    Count,
    Scope,
    CreateFlex,
    notes: "declarative FlexVerse View wrap layout with Label children"
);
