// parents: @.frostline/graph/m-pytest-performance.xml
#load "../fixtures/benchmark.csx"

using System;
using FlexVerse;
using UnityEngine;

// Measurement boundaries for every other benchmark: what the timer and the allocation
// counter cost on their own, before any workload. Control cases are stored as-is and
// are never subtracted from workload or comparison cases.

const string Scenario = "performance/test_measurement_boundaries.csx";
const string Kind = "control";
const float Width = 520f;
const float Height = 420f;
const float LabelHeight = 22f;
const string Control = "control";

Bench.BeginScenario(Scenario);

// 1. Empty area: no benchmark window at all, whole-frame intervals only.
await Bench.MeasureFrames(
    "control:empty-area",
    Scenario,
    "control",
    Kind,
    Control,
    "none",
    0,
    "frame: Time.unscaledDeltaTime of the game loop with no benchmark window; no UI pass is recorded",
    notes: "engine frame delta, frame-rate floor of the session; harness WaitFrames(1) spans two game frames"
);

// 2. Empty Verse window: the timed region contains nothing but the scene callback.
BenchScene CreateEmptyVerseWindow()
{
    return new BenchScene
    {
        Name = "control-empty-verse-window",
        Width = Width,
        Height = Height,
        Render = (rect, info) => { },
    };
}

await Bench.Measure(
    "control:empty-verse-window",
    Scenario,
    "control",
    Kind,
    Control,
    "verse",
    0,
    "UI pass: DoWindowContents with an empty scene (timer + allocation counter overhead); frame: full game frame including window chrome",
    CreateEmptyVerseWindow,
    notes: "empty window body, no widgets"
);

// 3. Empty FlexVerse root: one View with no children through FVUI.Render.
BenchScene CreateEmptyRoot()
{
    var key = $"bench:control:empty-root:{Guid.NewGuid():N}";
    var root = new View
    {
        Key = "root",
        Width = 100f.Percent(),
        Height = 100f.Percent(),
    };
    var contentWidth = Width - BenchmarkWindow.ChromeMargin * 2f;
    var contentHeight = Height - BenchmarkWindow.ChromeMargin * 2f;
    var scene = new BenchScene { Name = "control-empty-flexverse-root", Width = Width, Height = Height };
    scene.OnReady = () =>
    {
        var engine = FVUI.GetEngine(key);
        Assert.NotNull(engine, "empty root engine missing");
        Assert.Equal(1, engine.GetLayoutResults().Count, "empty root layout count");
        Bench.AssertRootRect(engine, new Rect(0f, 0f, contentWidth, contentHeight), 0.75f, "empty root");
    };
    scene.Render = (rect, info) =>
    {
        FVUI.Render(key, rect, root);
        info.DidLayout = FVUI.GetEngine(key).DidLayoutCalculationHappenThisCycle;
        info.Calls = 0;
    };
    scene.DisposeAction = () => FVUI.Release(key);
    return scene;
}

await Bench.Measure(
    "control:empty-flexverse-root",
    Scenario,
    "control",
    Kind,
    Control,
    "flexverse",
    0,
    "UI pass: FVUI.Render of an empty View root (engine, tree and layout bookkeeping); frame: full game frame including window chrome",
    CreateEmptyRoot,
    notes: "empty View root, no children, no background"
);

// 4. Single Label: one Label child under a View root.
BenchScene CreateSingleLabel()
{
    var key = $"bench:control:single-label:{Guid.NewGuid():N}";
    var root = new View
    {
        Key = "root",
        Width = 100f.Percent(),
        Height = 100f.Percent(),
        Children = new WidgetList
        {
            new Label
            {
                Key = "label",
                Content = "Control label",
                Width = 100f.Percent(),
                Height = LabelHeight.Point(),
                TextWrap = false,
                TextAlign = TextAnchor.MiddleLeft,
                Color = Color.white,
            },
        },
    };
    var contentWidth = Width - BenchmarkWindow.ChromeMargin * 2f;
    var scene = new BenchScene { Name = "control-single-label", Width = Width, Height = Height };
    scene.OnReady = () =>
    {
        var engine = FVUI.GetEngine(key);
        Assert.NotNull(engine, "single label engine missing");
        Assert.Equal(2, engine.GetLayoutResults().Count, "single label layout count");
        Bench.AssertRootRect(engine, new Rect(0f, 0f, contentWidth, Height - BenchmarkWindow.ChromeMargin * 2f), 0.75f, "single label root");
        Bench.AssertRect(engine, "label", new Rect(0f, 0f, contentWidth, LabelHeight), 0.75f, "single label child");
    };
    scene.Render = (rect, info) =>
    {
        FVUI.Render(key, rect, root);
        info.DidLayout = FVUI.GetEngine(key).DidLayoutCalculationHappenThisCycle;
        info.Calls = 1;
    };
    scene.DisposeAction = () => FVUI.Release(key);
    return scene;
}

await Bench.Measure(
    "control:single-label",
    Scenario,
    "control",
    Kind,
    Control,
    "flexverse",
    1,
    "UI pass: FVUI.Render of a View root with one Label; frame: full game frame including window chrome",
    CreateSingleLabel,
    notes: "one Label, cost minus the empty root is the per-label floor"
);
