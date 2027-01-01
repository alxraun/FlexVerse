// parents: @.frostline/graph/m-pytest-performance.xml
#load "../fixtures/benchmark.csx"

using System;
using FlexVerse;
using UnityEngine;

// Separates definition construction from engine processing and checks local change:
// baseline only builds widget definitions; active builds the same definitions and
// processes them through FVUI.Render while changing one row's color (visual only).

const string Scenario = "performance/test_layout_locality.csx";
const int Count = 100;
const float RowHeight = 18f;
const float Width = 560f;
const float Height = 460f;
const string Scope =
    "UI pass: baseline definition construction only vs active definition construction + FVUI.Render; one row color changes per frame, layout must remain stable; frame: full game frame";

var Background = new Color(0.07f, 0.08f, 0.11f, 1f);
var TextColor = new Color(0.95f, 0.96f, 0.98f, 1f);
var BaseRow = new Color(0.16f, 0.20f, 0.27f, 1f);
var ChangedRow = new Color(0.32f, 0.24f, 0.16f, 1f);

Bench.BeginScenario(Scenario);

View BuildRoot(int changed, out StaticBehavior<Color> changedColor)
{
    changedColor = new StaticBehavior<Color> { Target = ChangedRow };
    var rows = new WidgetList();
    for (var i = 0; i < Count; i++)
    {
        rows.Add(
            new View
            {
                Key = $"row-{i}",
                Width = 100f.Percent(),
                Height = RowHeight.Point(),
                BackgroundColor = i == changed ? changedColor : BaseRow,
                Children = new WidgetList
                {
                    new Label
                    {
                        Key = $"row-text-{i}",
                        Content = $"Stable row {i:D3}",
                        Width = 100f.Percent(),
                        Height = 100f.Percent(),
                        TextWrap = false,
                        TextAlign = TextAnchor.MiddleLeft,
                        Color = TextColor,
                    },
                },
            }
        );
    }
    return new View
    {
        Key = "root",
        Width = 100f.Percent(),
        Height = 100f.Percent(),
        PaddingAll = 16f.Point(),
        FlexDirection = FlexDirections.Column,
        BackgroundColor = Background,
        Children = rows,
    };
}

BenchScene CreateScene(bool active)
{
    var key = $"bench:layout-locality:{Guid.NewGuid():N}";
    var scene = new BenchScene
    {
        Name = active ? "layout-locality-active" : "layout-locality-baseline",
        Width = Width,
        Height = Height,
    };
    var frame = 0;
    var changed = 0;
    long layoutPasses = 0;
    Widget row0Instance = null;
    Widget lastInstance = null;
    Rect row0Rect = default;
    scene.OnReady = () =>
    {
        if (!active)
            return;
        row0Instance = FVUI.GetEngine(key)?.GetInstanceByKey("row-0");
    };
    scene.OnRecordStart = () =>
    {
        layoutPasses = 0;
        if (active)
        {
            var engine = FVUI.GetEngine(key);
            Assert.NotNull(engine, "layout locality engine missing");
            Assert.Equal(Count * 2 + 1, engine.GetLayoutResults().Count, "layout locality layout count");
            Bench.AssertRootRect(engine, new Rect(0f, 0f, Width - 36f, Height - 36f), 0.75f, "locality root");
            Bench.AssertRect(engine, "row-0", new Rect(16f, 16f, Width - 68f, RowHeight), 0.75f, "locality first row");
            Bench.AssertRect(
                engine,
                $"row-{Count - 1}",
                new Rect(16f, 16f + (Count - 1) * RowHeight, Width - 68f, RowHeight),
                0.75f,
                "locality last row"
            );
            row0Instance = engine.GetInstanceByKey("row-0");
            lastInstance = engine.GetInstanceByKey($"row-{Count - 1}");
            row0Rect = engine.GetLayoutResults()[row0Instance];
        }
    };
    scene.OnRecordEnd = () =>
    {
        if (!active)
            return;
        Assert.Equal(0L, layoutPasses, "visual-only color changes must not relayout");
        var engine = FVUI.GetEngine(key);
        Assert.True(object.ReferenceEquals(row0Instance, engine.GetInstanceByKey("row-0")), "locality row identity");
        Assert.True(object.ReferenceEquals(lastInstance, engine.GetInstanceByKey($"row-{Count - 1}")), "locality last identity");
        Assert.Equal(row0Rect, engine.GetLayoutResults()[row0Instance], "locality first row rect stable");
    };
    scene.Render = (rect, info) =>
    {
        if (active)
        {
            changed = frame % Count;
            var root = BuildRoot(changed, out var changedColor);
            FVUI.Render(key, rect, root);
            var engine = FVUI.GetEngine(key);
            info.DidLayout = engine.DidLayoutCalculationHappenThisCycle;
            if (info.DidLayout)
                layoutPasses++;
        }
        else
        {
            var root = BuildRoot(0, out var changedColor);
        }
        info.Calls = Count + 1;
        frame++;
    };
    scene.DisposeAction = () =>
    {
        if (active)
        {
            FVUI.Release(key);
            Assert.Null(FVUI.GetEngine(key), "layout locality engine leaked");
        }
    };
    return scene;
}

await Bench.Measure(
    "layout-locality:100:baseline",
    Scenario,
    "layout_locality",
    "workload",
    "baseline",
    "baseline",
    Count,
    Scope,
    () => CreateScene(false),
    notes: "definition construction only, no engine processing"
);
await Bench.Measure(
    "layout-locality:100:active",
    Scenario,
    "layout_locality",
    "workload",
    "active",
    "active",
    Count,
    Scope,
    () => CreateScene(true),
    notes: "definition construction plus FVUI.Render; one row color changes each frame without relayout"
);
Bench.Check("layout_locality", Count, "workload", "verified", 0);
