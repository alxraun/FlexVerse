// parents: @.frostline/graph/m-pytest-performance.xml
#load "../fixtures/benchmark.csx"

using System;
using System.Diagnostics;
using FlexVerse;
using UnityEngine;

// Lifecycle and long-run retention: baseline keeps one engine mounted and changes
// the list each frame; active opens a fresh engine, draws, changes the list, draws
// again and closes it every pass. Engine, behavior and pass-cost checks are asserted.

const string Scenario = "performance/test_lifecycle.csx";
const int Count = 16;
const float Width = 520f;
const float Height = 420f;
const string Scope =
    "UI pass: baseline steady mounted list update vs active open + first draw + list change + close cycle; frame: full game frame";

var Background = new Color(0.07f, 0.08f, 0.11f, 1f);
var TextColor = new Color(0.95f, 0.96f, 0.98f, 1f);

Bench.BeginScenario(Scenario);

View BuildRoot(int count, int step, out StaticBehavior<string> title)
{
    title = new StaticBehavior<string> { Target = $"List step {step}" };
    var children = new WidgetList
    {
        new Label
        {
            Key = "title",
            Content = title,
            Width = 100f.Percent(),
            Height = 24f.Point(),
            TextWrap = false,
            Color = TextColor,
        },
    };
    for (var i = 0; i < count; i++)
    {
        children.Add(
            new Label
            {
                Key = $"row-{i}",
                Content = $"Row {i:D2} step {step}",
                Width = 100f.Percent(),
                Height = 20f.Point(),
                TextWrap = false,
                TextAlign = TextAnchor.MiddleLeft,
                Color = TextColor,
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
        Children = children,
    };
}

BenchScene CreateLifecycleScene(bool cycle)
{
    var key = $"bench:lifecycle:{Guid.NewGuid():N}";
    var scene = new BenchScene
    {
        Name = cycle ? "lifecycle-active" : "lifecycle-baseline",
        Width = Width,
        Height = Height,
    };
    var step = 0;
    var cycleIndex = 0;
    long openTicks = 0,
        changeTicks = 0,
        closeTicks = 0;
    long cycles = 0;
    long layoutPasses = 0;
    var registeredBefore = EngineRegistry.List().Count;
    var lastTween = (TweenBehavior<float>)null;
    var passTimes = new double[2400];
    var passCount = 0;
    var measuring = false;

    scene.OnReady = () =>
    {
        if (!cycle && FVUI.GetEngine(key) == null)
        {
            var root = BuildRoot(Count, 0, out var title);
            FVUI.Render(key, new Rect(0f, 0f, Width - 36f, Height - 36f), root);
            var engine = FVUI.GetEngine(key);
            Assert.NotNull(engine, "lifecycle baseline engine missing");
            Assert.Equal(Count + 2, engine.GetLayoutResults().Count, "lifecycle baseline layout count");
            title.Reset();
        }
    };
    scene.OnRecordStart = () =>
    {
        step = 0;
        cycleIndex = 0;
        openTicks = changeTicks = closeTicks = cycles = 0;
        layoutPasses = 0;
        passCount = 0;
        measuring = true;
    };
    scene.OnRecordEnd = () =>
    {
        measuring = false;
        if (cycle)
        {
            Assert.True(cycles >= Bench.MeasuredFrames - 2, $"lifecycle cycles {cycles}");
            Assert.True(openTicks > 0 && changeTicks > 0 && closeTicks > 0, "lifecycle phases measured");
            Assert.Equal(registeredBefore, EngineRegistry.List().Count, "lifecycle leaked engines");
            Assert.NotNull(lastTween, "lifecycle behavior reused");
            Assert.Equal(Behavior.Lifecycle.Inactive, lastTween.State, "lifecycle behavior reset");
            Assert.Equal(0f, lastTween.Value, "lifecycle behavior must not update after release");
            lastTween.Target = 1f;
            FlexVerseRoot.Instance.BehaviorUpdater.Update(1f / 60f);
            Assert.Equal(0f, lastTween.Value, "released tween must stay unsubscribed");
            lastTween.Reset();
            Console.WriteLine(
                $"BENCH_CHECK\tlifecycle\t{Count}\tphases\tcycles={cycles};"
                    + $"open_ms={openTicks * 1000.0 / Stopwatch.Frequency / cycles:F4};"
                    + $"change_ms={changeTicks * 1000.0 / Stopwatch.Frequency / cycles:F4};"
                    + $"close_ms={closeTicks * 1000.0 / Stopwatch.Frequency / cycles:F4}\t0"
            );
        }
        else
        {
            Assert.Equal(registeredBefore + 1, EngineRegistry.List().Count, "lifecycle baseline engine count");
        }
        if (passCount >= 200)
        {
            double firstSum = 0,
                lastSum = 0;
            for (var i = 0; i < 100; i++)
            {
                firstSum += passTimes[i];
                lastSum += passTimes[passCount - 1 - i];
            }
            Console.WriteLine(
                $"BENCH_CHECK\tlifecycle\t{Count}\tstability\tfirst_pass_ms={firstSum / 100:F4};last_pass_ms={lastSum / 100:F4}\t0"
            );
            Assert.True(
                lastSum / 100 <= Math.Max(firstSum / 100 * 4.0, 0.5),
                "lifecycle pass cost grew after warmup"
            );
        }
    };
    scene.Render = (rect, info) =>
    {
        var start = Stopwatch.GetTimestamp();
        if (cycle)
        {
            var keyOpen = $"{key}:{cycleIndex++}";
            var tween = new TweenBehavior<float>
            {
                Value = 0f,
                Target = 1f,
                Duration = 1000f,
                Easing = Easing.Linear,
            };
            lastTween = tween;
            var openRoot = BuildRoot(Count, step, out var title);
            openRoot.Rotate = tween;
            var openStart = Stopwatch.GetTimestamp();
            FVUI.Render(keyOpen, rect, openRoot);
            openTicks += Stopwatch.GetTimestamp() - openStart;
            var openEngine = FVUI.GetEngine(keyOpen);
            Assert.NotNull(openEngine, "lifecycle open engine missing");
            Assert.Equal(Count + 2, openEngine.GetLayoutResults().Count, "lifecycle open layout count");

            var changeStart = Stopwatch.GetTimestamp();
            var changedRoot = BuildRoot(Count + (step % 2), step + 1, out var changedTitle);
            FVUI.Render(keyOpen, rect, changedRoot);
            changeTicks += Stopwatch.GetTimestamp() - changeStart;
            Assert.Equal(
                Count + 2 + (step % 2),
                openEngine.GetLayoutResults().Count,
                "lifecycle changed layout count"
            );

            var closeStart = Stopwatch.GetTimestamp();
            Assert.True(FVUI.Release(keyOpen), "lifecycle release must find engine");
            closeTicks += Stopwatch.GetTimestamp() - closeStart;
            Assert.Null(FVUI.GetEngine(keyOpen), "lifecycle engine still registered after close");
            Assert.Equal(Behavior.Lifecycle.Inactive, title.State, "lifecycle prop behavior released");
            Assert.Equal(Behavior.Lifecycle.Inactive, changedTitle.State, "lifecycle changed behavior released");
            Assert.Equal(Behavior.Lifecycle.Inactive, tween.State, "lifecycle tween released");
            Assert.Equal(0f, tween.Value, "lifecycle behavior must not update after release");
            title.Reset();
            changedTitle.Reset();
            tween.Reset();
            step++;
            cycles++;
        }
        else
        {
            var root = BuildRoot(Count, step++, out var title);
            FVUI.Render(key, rect, root);
            var engine = FVUI.GetEngine(key);
            info.DidLayout = engine.DidLayoutCalculationHappenThisCycle;
            if (info.DidLayout)
                layoutPasses++;
            title.Reset();
        }
        info.Calls = Count + 1;
        if (measuring && passCount < passTimes.Length)
            passTimes[passCount++] = (Stopwatch.GetTimestamp() - start) * 1000.0 / Stopwatch.Frequency;
    };
    scene.DisposeAction = () =>
    {
        if (!cycle)
        {
            FVUI.Release(key);
            Assert.Equal(registeredBefore, EngineRegistry.List().Count, "lifecycle baseline engine leaked");
        }
    };
    return scene;
}

await Bench.Measure(
    "lifecycle:16:baseline",
    Scenario,
    "lifecycle",
    "workload",
    "baseline",
    "baseline",
    Count,
    Scope,
    () => CreateLifecycleScene(false),
    notes: "one mounted engine, list rebuilt and updated each pass"
);
await Bench.Measure(
    "lifecycle:16:active",
    Scenario,
    "lifecycle",
    "workload",
    "active",
    "active",
    Count,
    Scope,
    () => CreateLifecycleScene(true),
    notes: "open, first draw, list change, close every pass; engines and subscriptions checked absent"
);
Bench.Check("lifecycle", Count, "workload", "verified", 0);
