// parents: @.frostline/graph/m-pytest-performance.xml
#load "../fixtures/benchmark.csx"

using System;
using FlexVerse;
using UnityEngine;

const string Scenario = "performance/test_layout_changes.csx";
Bench.BeginScenario(Scenario);

BenchScene CreateLayoutScene(int size, bool active)
{
    var key = $"bench:layout:{Guid.NewGuid():N}";
    var scene = new BenchScene { Name = $"layout-{size}-{(active ? "active" : "baseline")}", Width = 560f, Height = 460f };
    var phase = new StaticBehavior<float> { Target = 0f };
    phase.Activate();
    var width = phase.Select(p => (120f + p * 80f).Point());
    var children = new WidgetList();
    for (var i = 0; i < size; i++)
    {
        children.Add(
            new View
            {
                Key = $"item-{i}",
                Width = width,
                Height = 24f.Point(),
                MarginBottom = 2f.Point(),
                BackgroundColor = new Color(0.18f, 0.22f, 0.30f, 1f),
                Children = new WidgetList
                {
                    new Label
                    {
                        Key = $"text-{i}",
                        Content = $"Row {i:D3}",
                        Width = 100f.Percent(),
                        Height = 100f.Percent(),
                        TextWrap = false,
                        TextAlign = TextAnchor.MiddleLeft,
                        Color = Color.white,
                    },
                },
            }
        );
    }
    var root = new View
    {
        Key = "root",
        Width = 100f.Percent(),
        Height = 100f.Percent(),
        PaddingAll = 16f.Point(),
        FlexDirection = FlexDirections.Column,
        AlignItems = Align.FlexStart,
        BackgroundColor = new Color(0.07f, 0.08f, 0.11f, 1f),
        Children = new WidgetList(children),
    };
    var contentWidth = scene.Width - 36f;
    var lastFrame = -1;
    var toggles = 0;
    long layoutPasses = 0;
    scene.OnReady = () =>
    {
        var engine = FVUI.GetEngine(key);
        Assert.NotNull(engine, "layout engine is not registered");
        Assert.Equal(size * 2 + 1, engine.GetLayoutResults().Count, "layout entry count");
        Bench.AssertRootRect(engine, new Rect(0f, 0f, contentWidth, scene.Height - 36f), 0.75f, "layout root");
        Bench.AssertRect(engine, "item-0", new Rect(16f, 16f, 120f, 24f), 0.75f, "layout first item");
        Bench.AssertRect(engine, $"item-{size - 1}", new Rect(16f, 16f + (size - 1) * 26f, 120f, 24f), 0.75f, "layout last item");
        Bench.AssertRect(engine, "text-0", new Rect(16f, 16f, 120f, 24f), 0.75f, "layout first label");
    };
    scene.OnRecordStart = () =>
    {
        layoutPasses = 0;
        toggles = 0;
    };
    scene.OnRecordEnd = () =>
    {
        if (active)
        {
            Assert.True(toggles >= Bench.MeasuredFrames - 2, $"layout changes {toggles}");
            Assert.True(layoutPasses >= Bench.MeasuredFrames / 2, $"layout passes {layoutPasses}");
        }
        else
        {
            Assert.Equal(0L, layoutPasses, "baseline must not relayout after warmup");
        }
        var engine = FVUI.GetEngine(key);
        Assert.Equal(size * 2 + 1, engine.GetLayoutResults().Count, "layout steady entry count");
    };
    scene.Render = (rect, info) =>
    {
        if (active)
        {
            var frame = Time.frameCount;
            if (frame != lastFrame)
            {
                lastFrame = frame;
                phase.Target = phase.Target > 0.5f ? 0f : 1f;
                toggles++;
            }
        }
        FVUI.Render(key, rect, root);
        var engine = FVUI.GetEngine(key);
        info.DidLayout = engine.DidLayoutCalculationHappenThisCycle;
        if (info.DidLayout)
            layoutPasses++;
        info.Calls = size + 1;
    };
    scene.DisposeAction = () =>
    {
        FVUI.Release(key);
        phase.Reset();
    };
    return scene;
}

foreach (var size in new[] { 50, 200 })
{
    await Bench.Measure(
        $"layout-changes:{size}:baseline",
        Scenario,
        "layout_changes",
        "workload",
        "baseline",
        "baseline",
        size,
        "UI pass: FVUI.Render (reactive layout change on first pass of each frame, reconcile, geometry, render); frame: full game frame",
        () => CreateLayoutScene(size, false),
        notes: "stable width, no changes after warmup"
    );
    await Bench.Measure(
        $"layout-changes:{size}:active",
        Scenario,
        "layout_changes",
        "workload",
        "active",
        "active",
        size,
        "UI pass: FVUI.Render (reactive layout change on first pass of each frame, reconcile, geometry, render); frame: full game frame",
        () => CreateLayoutScene(size, true),
        notes: "shared width behavior toggles each frame, forcing Flexbox relayout"
    );
    Bench.Check("layout_changes", size, "workload", "verified", 0);
}
