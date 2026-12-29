// parents: @.frostline/graph/m-pytest-performance.xml
#load "../fixtures/benchmark.csx"

using System;
using FlexVerse;
using UnityEngine;

const string Scenario = "performance/test_rendering.csx";
Bench.BeginScenario(Scenario);

BenchScene CreateRenderingScene(int size, bool cards)
{
    var key = $"bench:rendering:{Guid.NewGuid():N}";
    var scene = new BenchScene
    {
        Name = $"rendering-{size}-{(cards ? "active" : "baseline")}",
        Width = 760f,
        Height = 520f,
    };
    var children = new WidgetList();
    if (cards)
    {
        var palette = new[]
        {
            new Color(0.20f, 0.34f, 0.52f, 1f),
            new Color(0.42f, 0.26f, 0.38f, 1f),
            new Color(0.24f, 0.43f, 0.34f, 1f),
            new Color(0.48f, 0.38f, 0.18f, 1f),
        };
        for (var i = 0; i < size; i++)
        {
            children.Add(
                new View
                {
                    Key = $"card-{i}",
                    Width = 150f.Point(),
                    Height = 70f.Point(),
                    MarginRight = 6f.Point(),
                    MarginBottom = 6f.Point(),
                    BackgroundColor = palette[i % palette.Length],
                    BorderColor = new Color(0.85f, 0.88f, 0.92f, 1f),
                    BorderAll = 1f.Point(),
                    BorderRadius = 6f,
                    BoxShadow = new Shadow(
                        new Vector2(2f, 2f),
                        4f,
                        0f,
                        new Color(0f, 0f, 0f, 0.35f)
                    ),
                    Children = new WidgetList
                    {
                        new Label
                        {
                            Key = $"card-title-{i}",
                            Content = $"Card {i:D3}",
                            Width = 100f.Percent(),
                            Height = 100f.Percent(),
                            PaddingLeft = 8f.Point(),
                            TextWrap = false,
                            TextAlign = TextAnchor.MiddleLeft,
                            Font = GameFont.Small,
                            Color = Color.white,
                        },
                    },
                }
            );
        }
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
        Children = children,
    };
    var contentWidth = scene.Width - 36f;
    long layoutPasses = 0;
    scene.OnReady = () =>
    {
        var engine = FVUI.GetEngine(key);
        Assert.NotNull(engine, "rendering engine is not registered");
        Bench.AssertRootRect(engine, new Rect(0f, 0f, contentWidth, scene.Height - 36f), 0.75f, "rendering root");
        if (cards)
        {
            Assert.Equal(size * 2 + 1, engine.GetLayoutResults().Count, "rendering layout entry count");
            Bench.AssertRect(engine, "card-0", new Rect(16f, 16f, 150f, 70f), 0.75f, "rendering first card");
        }
        else
        {
            Assert.Equal(1, engine.GetLayoutResults().Count, "rendering baseline layout count");
        }
    };
    scene.OnRecordStart = () => layoutPasses = 0;
    scene.OnRecordEnd = () =>
    {
        Assert.Equal(0L, layoutPasses, "rendering workload must not relayout after warmup");
        var engine = FVUI.GetEngine(key);
        Assert.Equal(
            cards ? size * 2 + 1 : 1,
            engine.GetLayoutResults().Count,
            "rendering steady layout count"
        );
    };
    scene.Render = (rect, info) =>
    {
        FVUI.Render(key, rect, root);
        var engine = FVUI.GetEngine(key);
        info.DidLayout = engine.DidLayoutCalculationHappenThisCycle;
        if (info.DidLayout)
            layoutPasses++;
        info.Calls = cards ? size + 1 : 1;
    };
    scene.DisposeAction = () => FVUI.Release(key);
    return scene;
}

foreach (var size in new[] { 20, 80 })
{
    await Bench.Measure(
        $"rendering:{size}:baseline",
        Scenario,
        "rendering",
        "workload",
        "baseline",
        "baseline",
        size,
        "UI pass: FVUI.Render static root with panel surface only; frame: full game frame",
        () => CreateRenderingScene(size, false),
        notes: "root surface only"
    );
    await Bench.Measure(
        $"rendering:{size}:active",
        Scenario,
        "rendering",
        "workload",
        "active",
        "active",
        size,
        "UI pass: FVUI.Render styled cards (background, border, radius, shadow, label); frame: full game frame",
        () => CreateRenderingScene(size, true),
        notes: $"{size} styled cards with border, radius, shadow and labels"
    );
    Bench.Check("rendering", size, "workload", "verified", 0);
}
