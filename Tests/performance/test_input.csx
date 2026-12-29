// parents: @.frostline/graph/m-pytest-performance.xml
#load "../fixtures/benchmark.csx"

using System;
using FlexVerse;
using UnityEngine;

const string Scenario = "performance/test_input.csx";
Bench.BeginScenario(Scenario);

BenchScene CreateInputScene(int size, bool active)
{
    var key = $"bench:input:{Guid.NewGuid():N}";
    var scene = new BenchScene
    {
        Name = $"input-{size}-{(active ? "active" : "baseline")}",
        Width = 600f,
        Height = 420f,
        ParkLocal = new Vector2(8f, 8f),
    };
    var clicks = 0;
    var buttons = new WidgetList();
    for (var i = 0; i < size; i++)
    {
        var index = i;
        buttons.Add(
            new Button
            {
                Key = $"btn-{i}",
                Label = $"Action {index:D2}",
                Width = 82f.Point(),
                Height = 20f.Point(),
                MarginRight = 2f.Point(),
                MarginBottom = 2f.Point(),
                OnClick = new Action(() => clicks++),
            }
        );
    }
    var root = new View
    {
        Key = "root",
        Width = 100f.Percent(),
        Height = 100f.Percent(),
        PaddingAll = 16f.Point(),
        FlexDirection = FlexDirections.Row,
        FlexWrap = Wrap.Wrap,
        AlignContent = Align.FlexStart,
        AlignItems = Align.FlexStart,
        BackgroundColor = new Color(0.07f, 0.08f, 0.11f, 1f),
        Children = buttons,
    };
    var contentWidth = scene.Width - 36f;
    var pointsX = new float[size];
    var pointsY = new float[size];
    var synthetic = new Event { type = EventType.MouseMove };
    var eventIndex = 0;
    long layoutPasses = 0;
    scene.OnReady = () =>
    {
        var engine = FVUI.GetEngine(key);
        Assert.NotNull(engine, "input engine is not registered");
        Assert.Equal(size + 1, engine.GetLayoutResults().Count, "input layout entry count");
        Bench.AssertRootRect(engine, new Rect(0f, 0f, contentWidth, scene.Height - 36f), 0.75f, "input root");
        Bench.AssertRect(engine, "btn-0", new Rect(16f, 16f, 82f, 20f), 0.75f, "input first button");
        for (var i = 0; i < size; i++)
        {
            var button = engine.GetInstanceByKey($"btn-{i}");
            Assert.NotNull(button, $"input button btn-{i} missing");
            Assert.True(
                engine.GetLayoutResults().TryGetValue(button, out var rect),
                $"input button btn-{i} has no layout rect"
            );
            pointsX[i] = rect.x + rect.width * 0.5f;
            pointsY[i] = rect.y + rect.height * 0.5f;
        }
    };
    scene.OnRecordStart = () =>
    {
        layoutPasses = 0;
        clicks = 0;
        eventIndex = 0;
    };
    scene.OnRecordEnd = () =>
    {
        Assert.Equal(0L, layoutPasses, "input workload must not relayout after warmup");
        if (active)
        {
            Assert.True(clicks >= 50, $"synthetic input actions {clicks}, events {eventIndex}");
        }
        else
        {
            Assert.Equal(0, clicks, "baseline input must not click");
        }
        var engine = FVUI.GetEngine(key);
        Assert.Equal(size + 1, engine.GetLayoutResults().Count, "input steady layout count");
    };
    scene.Render = (rect, info) =>
    {
        var button = (eventIndex / 3) % size;
        var stage = eventIndex % 3;
        synthetic.type = stage == 0 ? EventType.MouseMove
            : stage == 1 ? EventType.MouseDown
            : EventType.MouseUp;
        synthetic.mousePosition = active
            ? new Vector2(pointsX[button], pointsY[button])
            : new Vector2(8f, 8f);
        synthetic.button = 0;
        var saved = Event.current;
        Event.current = synthetic;
        try
        {
            FVUI.Render(key, rect, root);
        }
        finally
        {
            Event.current = saved;
        }
        eventIndex++;
        var engine = FVUI.GetEngine(key);
        info.DidLayout = engine.DidLayoutCalculationHappenThisCycle;
        if (info.DidLayout)
            layoutPasses++;
        info.Calls = 1;
    };
    scene.DisposeAction = () => FVUI.Release(key);
    return scene;
}

foreach (var size in new[] { 30, 90 })
{
    await Bench.Measure(
        $"input:{size}:baseline",
        Scenario,
        "input",
        "workload",
        "baseline",
        "baseline",
        size,
        "UI pass: FVUI.Render with synthetic pointer move/down/up events on the root background; frame: full game frame",
        () => CreateInputScene(size, false),
        notes: "synthetic pointer events on root background, no button clicks"
    );
    await Bench.Measure(
        $"input:{size}:active",
        Scenario,
        "input",
        "workload",
        "active",
        "active",
        size,
        "UI pass: FVUI.Render with one synthetic pointer event per pass (move/down/up cycle); frame: full game frame",
        () => CreateInputScene(size, true),
        notes: "synthetic hover and click dispatch across all buttons"
    );
    Bench.Check("input", size, "workload", "verified", 0);
}
