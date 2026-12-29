// parents: @.frostline/graph/m-pytest-performance.xml
#load "../fixtures/benchmark.csx"

using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;

const string Scenario = "performance/test_behaviors.csx";
Bench.BeginScenario(Scenario);

BenchScene CreateBehaviorScene(int size, bool animated)
{
    var key = $"bench:behaviors:{Guid.NewGuid():N}";
    var scene = new BenchScene
    {
        Name = $"behaviors-{size}-{(animated ? "active" : "baseline")}",
        Width = 560f,
        Height = 460f,
    };
    var tweens = new List<TweenBehavior<float>>();
    var children = new WidgetList();
    long updates = 0;
    long completes = 0;
    for (var i = 0; i < size; i++)
    {
        Widget item;
        if (animated)
        {
            var tween = new TweenBehavior<float>
            {
                Value = 0f,
                Target = 1f,
                Duration = 1f,
                Easing = Easing.SineEaseInOut,
            };
            tween.OnUpdate += _ => updates++;
            tween.OnComplete += () =>
            {
                completes++;
                tween.Target = tween.Target > 0.5f ? 0f : 1f;
            };
            tween.Activate();
            FlexVerseRoot.Instance.BehaviorUpdater.Subscribe(tween);
            tweens.Add(tween);
            var translate = tween.Select(p => new Vector2(Mathf.Lerp(-6f, 6f, p), 0f));
            var scale = tween.Select(p => new Vector2(1f + p * 0.04f, 1f + p * 0.04f));
            item = new View
            {
                Key = $"item-{i}",
                Width = 100f.Percent(),
                Height = 20f.Point(),
                Translate = translate,
                Scale = scale,
                BackgroundColor = new Color(0.18f, 0.25f, 0.36f, 1f),
                Children = new WidgetList
                {
                    new Label
                    {
                        Key = $"text-{i}",
                        Content = $"Animated row {i:D3}",
                        Width = 100f.Percent(),
                        Height = 100f.Percent(),
                        TextWrap = false,
                        TextAlign = TextAnchor.MiddleLeft,
                        Color = Color.white,
                    },
                },
            };
        }
        else
        {
            item = new View
            {
                Key = $"item-{i}",
                Width = 100f.Percent(),
                Height = 20f.Point(),
                BackgroundColor = new Color(0.18f, 0.25f, 0.36f, 1f),
                Children = new WidgetList
                {
                    new Label
                    {
                        Key = $"text-{i}",
                        Content = $"Animated row {i:D3}",
                        Width = 100f.Percent(),
                        Height = 100f.Percent(),
                        TextWrap = false,
                        TextAlign = TextAnchor.MiddleLeft,
                        Color = Color.white,
                    },
                },
            };
        }
        children.Add(item);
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
        Children = children,
    };
    var contentWidth = scene.Width - 36f;
    scene.OnReady = () =>
    {
        var engine = FVUI.GetEngine(key);
        Assert.NotNull(engine, "behavior engine is not registered");
        Assert.Equal(size * 2 + 1, engine.GetLayoutResults().Count, "behavior layout entry count");
        Bench.AssertRootRect(engine, new Rect(0f, 0f, contentWidth, scene.Height - 36f), 0.75f, "behavior root");
        Bench.AssertRect(engine, "item-0", new Rect(16f, 16f, contentWidth - 32f, 20f), 0.75f, "behavior first row");
    };
    scene.OnRecordStart = () =>
    {
        updates = 0;
        completes = 0;
    };
    scene.OnRecordEnd = () =>
    {
        if (animated)
        {
            Assert.True(updates >= Bench.MeasuredFrames * size / 2, $"behavior updates {updates}");
            Assert.True(completes > 0, "animated behaviors completed no cycles");
        }
        else
        {
            Assert.Equal(0L, updates, "baseline must not animate");
        }
        var engine = FVUI.GetEngine(key);
        Assert.Equal(size * 2 + 1, engine.GetLayoutResults().Count, "behavior steady layout count");
        Bench.AssertRect(engine, "item-0", new Rect(16f, 16f, contentWidth - 32f, 20f), 0.75f, "behavior steady first row");
    };
    scene.Render = (rect, info) =>
    {
        FVUI.Render(key, rect, root);
        var engine = FVUI.GetEngine(key);
        info.DidLayout = engine.DidLayoutCalculationHappenThisCycle;
        info.Calls = size + 1;
    };
    scene.DisposeAction = () =>
    {
        var updater = FlexVerseRoot.Instance.BehaviorUpdater;
        foreach (var tween in tweens)
        {
            updater.Unsubscribe(tween);
            tween.Reset();
        }
        FVUI.Release(key);
    };
    return scene;
}

foreach (var size in new[] { 20, 100 })
{
    await Bench.Measure(
        $"behaviors:{size}:baseline",
        Scenario,
        "behaviors",
        "workload",
        "baseline",
        "baseline",
        size,
        "UI pass: FVUI.Render with static props; frame: full game frame including FlexVerseRoot.Update/BehaviorUpdater",
        () => CreateBehaviorScene(size, false),
        notes: "same rows with static transforms"
    );
    await Bench.Measure(
        $"behaviors:{size}:active",
        Scenario,
        "behaviors",
        "workload",
        "active",
        "active",
        size,
        "UI pass: FVUI.Render with projected Tween transforms; frame: full game frame including FlexVerseRoot.Update/BehaviorUpdater ticks",
        () => CreateBehaviorScene(size, true),
        notes: "two Tween projections per row update through BehaviorUpdater"
    );
    Bench.Check("behaviors", size, "workload", "verified", 0);
}
