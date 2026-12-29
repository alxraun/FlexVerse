// parents: @.frostline/graph/m-pytest-performance.xml
#load "../fixtures/benchmark.csx"

using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;

const string Scenario = "performance/test_static_trees.csx";
Bench.BeginScenario(Scenario);

BenchScene CreateStaticTree(int size)
{
    var key = $"bench:static-trees:{Guid.NewGuid():N}";
    var scene = new BenchScene
    {
        Name = $"static-trees-{size}",
        Width = 560f,
        Height = 460f,
    };
    var behavior = new StaticBehavior<WidgetList>();
    var children = new WidgetList();
    for (var i = 0; i < size; i++)
    {
        children.Add(
            new Label
            {
                Key = $"label-{i}",
                Content = $"Static row {i:D3} — status nominal and readable",
                Width = 100f.Percent(),
                Height = 16f.Point(),
                TextWrap = false,
                TextAlign = TextAnchor.MiddleLeft,
                Color = Color.white,
            }
        );
    }
    behavior.Target = children;
    var root = new View
    {
        Key = "root",
        Width = 100f.Percent(),
        Height = 100f.Percent(),
        PaddingAll = 16f.Point(),
        FlexDirection = FlexDirections.Column,
        AlignItems = Align.FlexStart,
        BackgroundColor = new Color(0.07f, 0.08f, 0.11f, 1f),
        Children = behavior,
    };
    var contentWidth = scene.Width - 36f;
    long layoutPasses = 0;
    scene.OnReady = () =>
    {
        var engine = FVUI.GetEngine(key);
        Assert.NotNull(engine, "static tree engine is not registered");
        Assert.Equal(size + 1, engine.GetLayoutResults().Count, "static tree layout entry count");
        Bench.AssertRootRect(
            engine,
            new Rect(0f, 0f, contentWidth, scene.Height - 36f),
            0.75f,
            "static tree root"
        );
        Bench.AssertRect(
            engine,
            "label-0",
            new Rect(16f, 16f, contentWidth - 32f, 16f),
            0.75f,
            "static tree first label"
        );
        if (size > 1)
        {
            Bench.AssertRect(
                engine,
                $"label-{size - 1}",
                new Rect(16f, 16f + (size - 1) * 16f, contentWidth - 32f, 16f),
                0.75f,
                "static tree last label"
            );
        }
    };
    scene.OnRecordStart = () => layoutPasses = 0;
    scene.OnRecordEnd = () =>
    {
        Assert.Equal(0L, layoutPasses, "static tree must not relayout after warmup");
        var engine = FVUI.GetEngine(key);
        Assert.Equal(size + 1, engine.GetLayoutResults().Count, "static tree steady layout count");
    };
    scene.Render = (rect, info) =>
    {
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
        behavior.Reset();
    };
    return scene;
}

BenchScene CreateBaseline()
{
    var key = $"bench:static-empty:{Guid.NewGuid():N}";
    var scene = new BenchScene { Name = "static-empty", Width = 560f, Height = 460f };
    var bounds = new StaticBehavior<WidgetList> { Target = new WidgetList() };
    var root = new View
    {
        Key = "root",
        Width = 100f.Percent(),
        Height = 100f.Percent(),
        PaddingAll = 16f.Point(),
        FlexDirection = FlexDirections.Column,
        BackgroundColor = new Color(0.07f, 0.08f, 0.11f, 1f),
        Children = bounds,
    };
    scene.OnReady = () =>
    {
        var engine = FVUI.GetEngine(key);
        Assert.NotNull(engine, "baseline engine is not registered");
        Assert.Equal(1, engine.GetLayoutResults().Count, "baseline layout count");
    };
    scene.Render = (rect, info) =>
    {
        FVUI.Render(key, rect, root);
        var engine = FVUI.GetEngine(key);
        info.DidLayout = engine.DidLayoutCalculationHappenThisCycle;
        info.Calls = 1;
    };
    scene.DisposeAction = () =>
    {
        FVUI.Release(key);
        bounds.Reset();
    };
    return scene;
}

foreach (var size in new[] { 50, 200 })
{
    await Bench.Measure(
        $"static-trees:{size}:baseline",
        Scenario,
        "static_trees",
        "workload",
        "baseline",
        "baseline",
        size,
        "UI pass: FVUI.Render (reconcile, layout if dirty, geometry, event dispatch, render); frame: full game frame",
        CreateBaseline,
        notes: "empty root with panel background"
    );
    await Bench.Measure(
        $"static-trees:{size}:active",
        Scenario,
        "static_trees",
        "workload",
        "active",
        "active",
        size,
        "UI pass: FVUI.Render (reconcile, layout if dirty, geometry, event dispatch, render); frame: full game frame",
        () => CreateStaticTree(size),
        notes: $"{size} static labels in a column with fixed geometry"
    );
    Bench.Check("static_trees", size, "workload", "verified", 0);
}
