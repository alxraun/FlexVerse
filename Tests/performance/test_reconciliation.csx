// parents: @.frostline/graph/m-pytest-performance.xml
#load "../fixtures/benchmark.csx"

using System;
using FlexVerse;
using UnityEngine;

const string Scenario = "performance/test_reconciliation.csx";
Bench.BeginScenario(Scenario);

BenchScene CreateReconcileScene(int size, bool active)
{
    var key = $"bench:reconcile:{Guid.NewGuid():N}";
    var scene = new BenchScene
    {
        Name = $"reconcile-{size}-{(active ? "active" : "baseline")}",
        Width = 560f,
        Height = 460f,
    };
    View BuildRoot(int offset)
    {
        var rows = new WidgetList();
        for (var i = 0; i < size; i++)
        {
            var slot = (i + offset) % size;
            rows.Add(
                new View
                {
                    Key = $"row-{slot}",
                    Width = 100f.Percent(),
                    Height = 16f.Point(),
                    BackgroundColor = (slot % 2 == 0)
                        ? new Color(0.16f, 0.20f, 0.27f, 1f)
                        : new Color(0.10f, 0.13f, 0.18f, 1f),
                    Children = new WidgetList
                    {
                        new Label
                        {
                            Key = $"row-text-{slot}",
                            Content = $"Row {slot:D3} — stable keyed content",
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
        return new View
        {
            Key = "root",
            Width = 100f.Percent(),
            Height = 100f.Percent(),
            PaddingAll = 16f.Point(),
            FlexDirection = FlexDirections.Column,
            AlignItems = Align.FlexStart,
            BackgroundColor = new Color(0.07f, 0.08f, 0.11f, 1f),
            Children = rows,
        };
    }
    var contentWidth = scene.Width - 36f;
    var lastFrame = -1;
    var offset = 0;
    var offsetChanges = 0;
    long layoutPasses = 0;
    Widget firstInstance = null;
    Widget lastInstance = null;
    long frameVisits = 0;
    scene.OnReady = () =>
    {
        var engine = FVUI.GetEngine(key);
        Assert.NotNull(engine, "reconciliation engine is not registered");
        Assert.Equal(size * 2 + 1, engine.GetLayoutResults().Count, "reconciliation layout count");
        Bench.AssertRootRect(engine, new Rect(0f, 0f, contentWidth, scene.Height - 36f), 0.75f, "reconciliation root");
        var ordered = engine.GetChildren(engine.GetRoot());
        Assert.Equal(size, ordered.Count, "reconciliation child count");
        for (var i = 0; i < size; i++)
        {
            var row = ordered[i];
            var rowRect = engine.GetLayoutResults()[row];
            Bench.AssertApprox(16f + i * 16f, rowRect.y, 0.75f, $"reconciliation row {i} y");
            Bench.AssertApprox(contentWidth - 32f, rowRect.width, 0.75f, $"reconciliation row {i} width");
        }
        firstInstance = engine.GetInstanceByKey("row-0");
        lastInstance = engine.GetInstanceByKey($"row-{size - 1}");
        Assert.NotNull(firstInstance, "reconciliation first instance missing");
        Assert.NotNull(lastInstance, "reconciliation last instance missing");
    };
    scene.OnRecordStart = () =>
    {
        layoutPasses = 0;
        offsetChanges = 0;
        frameVisits = 0;
    };
    scene.OnRecordEnd = () =>
    {
        var engine = FVUI.GetEngine(key);
        Assert.True(object.ReferenceEquals(firstInstance, engine.GetInstanceByKey("row-0")), "keyed instance identity lost");
        Assert.True(object.ReferenceEquals(lastInstance, engine.GetInstanceByKey($"row-{size - 1}")), "keyed instance identity lost");
        Assert.Equal(size, engine.GetChildren(engine.GetRoot()).Count, "reconciled child count");
        if (active)
        {
            Assert.True(offsetChanges >= Bench.MeasuredFrames - 2, $"offset changes {offsetChanges}");
            Assert.True(layoutPasses > 0, "reconciliation must relayout");
            var children = engine.GetChildren(engine.GetRoot());
            Assert.True(
                !object.ReferenceEquals(children[0], firstInstance) || offset % size == 0,
                "active reconciliation must reorder children"
            );
        }
        else
        {
            var children = engine.GetChildren(engine.GetRoot());
            Assert.True(object.ReferenceEquals(children[0], firstInstance), "baseline order must stay stable");
        }
    };
    scene.Render = (rect, info) =>
    {
        if (active)
        {
            var frame = Time.frameCount;
            if (frame != lastFrame)
            {
                lastFrame = frame;
                offset = (offset + 1) % size;
                offsetChanges++;
                frameVisits++;
            }
        }
        var root = BuildRoot(active ? offset : 0);
        FVUI.Render(key, rect, root);
        var engine = FVUI.GetEngine(key);
        info.DidLayout = engine.DidLayoutCalculationHappenThisCycle;
        if (info.DidLayout)
            layoutPasses++;
        info.Calls = size;
    };
    scene.DisposeAction = () => FVUI.Release(key);
    return scene;
}

foreach (var size in new[] { 40, 160 })
{
    await Bench.Measure(
        $"reconciliation:{size}:baseline",
        Scenario,
        "reconciliation",
        "workload",
        "baseline",
        "baseline",
        size,
        "UI pass: new widget definitions reconciled each pass, stable keyed order; frame: full game frame",
        () => CreateReconcileScene(size, false),
        notes: "stable keyed child order rebuilt each pass"
    );
    await Bench.Measure(
        $"reconciliation:{size}:active",
        Scenario,
        "reconciliation",
        "workload",
        "active",
        "active",
        size,
        "UI pass: new widget definitions reconciled each pass, keyed order rotates each frame; frame: full game frame",
        () => CreateReconcileScene(size, true),
        notes: "keyed rows reorder every frame with instance identity preserved"
    );
    Bench.Check("reconciliation", size, "workload", "verified", 0);
}
