// parents: @.frostline/graph/m-pytest-performance.xml
#load "../fixtures/benchmark.csx"

using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;

// Isolated BehaviorUpdater measurement with a fixed deltaTime and no UI workload:
// baseline updates an empty updater, active updates 100 subscribed tweens.

const string Scenario = "performance/test_behavior_updater.csx";
const int Count = 100;
const float FixedDelta = 1f / 60f;
const string Scope =
    "Isolated BehaviorUpdater.Update(1/60) once per UI pass in an empty benchmark window; UI pass overhead only, frame: full game frame";

Bench.BeginScenario(Scenario);

BenchScene CreateUpdaterScene(bool active)
{
    var updater = new BehaviorUpdater();
    var tweens = new List<TweenBehavior<float>>();
    long updates = 0;
    long updateCalls = 0;
    var scene = new BenchScene
    {
        Name = active ? "behavior-updater-active" : "behavior-updater-baseline",
        Width = 260f,
        Height = 120f,
    };
    for (var i = 0; i < (active ? Count : 0); i++)
    {
        var tween = new TweenBehavior<float>
        {
            Value = 0f,
            Target = 1f,
            Duration = 1000f,
            Easing = Easing.Linear,
        };
        tween.OnUpdate += _ => updates++;
        tween.Activate();
        updater.Subscribe(tween);
        updater.Subscribe(tween); // must be idempotent
        tweens.Add(tween);
    }
    scene.OnRecordStart = () =>
    {
        updates = 0;
        updateCalls = 0;
    };
    scene.OnRecordEnd = () =>
    {
        if (active)
        {
            Assert.Equal((long)Count, (long)(tweens.Count), "active behavior count");
            Assert.Equal(updateCalls * Count, updates, "each subscribed tween updates once per call");
            Assert.True(updates > 0, "active tweens must update");
            for (var i = 0; i < tweens.Count; i++)
                Assert.True(tweens[i].IsUpdating, "active tween must not complete");
        }
        else
        {
            Assert.Equal(0L, updates, "baseline must not update");
        }
    };
    scene.Render = (rect, info) =>
    {
        updateCalls++;
        updater.Update(FixedDelta);
        info.Calls = 1;
    };
    scene.DisposeAction = () =>
    {
        var before = updates;
        foreach (var tween in tweens)
            updater.Unsubscribe(tween);
        updater.Update(FixedDelta);
        Assert.Equal(before, updates, "unsubscribed behaviors must not update");
        foreach (var tween in tweens)
            tween.Reset();
        updater.Clear();
    };
    return scene;
}

await Bench.Measure(
    "behavior-updater:100:baseline",
    Scenario,
    "behavior_updater",
    "workload",
    "baseline",
    "baseline",
    Count,
    Scope,
    () => CreateUpdaterScene(false),
    notes: "empty updater with fixed deltaTime"
);
await Bench.Measure(
    "behavior-updater:100:active",
    Scenario,
    "behavior_updater",
    "workload",
    "active",
    "active",
    Count,
    Scope,
    () => CreateUpdaterScene(true),
    notes: "100 subscribed tweens with idempotent subscription and fixed deltaTime"
);
Bench.Check("behavior_updater", Count, "workload", "verified", 0);
