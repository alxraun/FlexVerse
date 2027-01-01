// parents: @.frostline/graph/s-pytest.xml
#load "../lib/assert.csx"

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using FlexVerse;
using UnityEngine;
using Verse;

// Opt-in soak (marker: soak): thousands of open/change/close cycles with real
// IMGUI repaint rendering. Memory is measured only between series after a pause
// and forced GC, outside cycle/timing work. No arbitrary memory thresholds:
// assertions cover observable lifecycle, engine registry, subscription and
// weak-reference release; memory first/last series is reported for diagnosis.

using static SoakSettings;

SoakCounters.Reset();
var driver = new SoakDriver();
var window = new SoakWindow(driver);
Find.WindowStack.Add(window);
var finished = false;
var managedFirst = 0L;
var managedLast = 0L;
var baselineEngines = EngineRegistry.List().Count;
var deadline = Time.realtimeSinceStartup + TimeoutSeconds;
try
{
    await Rwh.WaitFrames(2);
    Assert.True(Find.WindowStack.IsOpen(window), "soak window closed unexpectedly");
    Assert.True(Find.WindowStack.GetsInput(window), "another window absorbs soak input");
    driver.Paused = false;
    while (!finished)
    {
        await Rwh.WaitFrames(1);
        if (driver.Failure != null)
            Assert.True(false, "soak cycle failed: " + driver.Failure);
        if (driver.PendingSeriesIndex >= 0)
        {
            var series = driver.PendingSeriesIndex;
            driver.PendingSeriesIndex = -1;
            Assert.Equal(series * CyclesPerSeries, driver.TotalCycles, "soak completed cycle count");
            Assert.Equal(driver.TotalCycles, SoakCounters.Mounted, "soak mount count");
            Assert.Equal(driver.TotalCycles, SoakCounters.Unmounted, "soak unmount count");
            Assert.Equal(baselineEngines, EngineRegistry.List().Count, "soak engine registry after series");

            // Measurement only between series, outside repaint/cycle work.
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            var managed = GC.GetTotalMemory(false);
            if (series == 1)
                managedFirst = managed;
            managedLast = managed;
            var gc0 = GC.CollectionCount(0);
            var gc1 = GC.CollectionCount(1);
            var gc2 = GC.CollectionCount(2);
            var pastAlive = SoakDriver.CountAliveWitnesses(driver.Witnesses, series - 1);
            Console.WriteLine(
                $"SOAK_SERIES\t{series}\tcycles={SoakSettings.CyclesPerSeries}\tmanaged_bytes={managed}\t"
                    + $"gc0={gc0}\tgc1={gc1}\tgc2={gc2}\tmounted={SoakCounters.Mounted}\t"
                    + $"unmounted={SoakCounters.Unmounted}\tengines={EngineRegistry.List().Count}\t"
                    + $"past_alive={pastAlive}"
            );
            Assert.Equal(0, pastAlive, $"soak retained objects from completed series before {series}");
            if (series < SeriesCount)
            {
                await Rwh.WaitFrames(3);
                driver.Paused = false;
            }
            else
            {
                // Final check includes the last series; give GC one more pause.
                await Rwh.WaitFrames(2);
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
                managedLast = GC.GetTotalMemory(false);
                var finalAlive = SoakDriver.CountAliveWitnesses(driver.Witnesses, SeriesCount);
                var gc0Final = GC.CollectionCount(0);
                var gc1Final = GC.CollectionCount(1);
                var gc2Final = GC.CollectionCount(2);
                Console.WriteLine(
                    $"SOAK_SUMMARY\tcycles={driver.TotalCycles}\tseries={SeriesCount}\t"
                        + $"mounted={SoakCounters.Mounted}\tunmounted={SoakCounters.Unmounted}\t"
                        + $"managed_first={managedFirst}\tmanaged_last={managedLast}\t"
                        + $"managed_delta={managedLast - managedFirst}\t"
                        + $"gc0={gc0Final}\tgc1={gc1Final}\tgc2={gc2Final}\t"
                        + $"past_alive={pastAlive}\tfinal_alive={finalAlive}\t"
                        + $"engines_before={baselineEngines}\tengines_after={EngineRegistry.List().Count}"
                );
                Assert.Equal(0, finalAlive, "soak retained objects from completed series");
                Assert.Equal(baselineEngines, EngineRegistry.List().Count, "soak leaked engines");
                finished = true;
            }
        }
        if (Time.realtimeSinceStartup > deadline)
            Assert.True(false, $"soak timed out after {TimeoutSeconds}s at cycle {driver.TotalCycles}");
    }
}
finally
{
    if (Find.WindowStack.IsOpen(window))
        Find.WindowStack.TryRemove(window, doCloseSound: false);
}

static class SoakSettings
{
    public const int SeriesCount = 5;
    public const int CyclesPerSeries = 400;
    public const int RowCount = 12;
    public const float WindowWidth = 480f;
    public const float WindowHeight = 360f;
    public const float TimeoutSeconds = 240f;
}

class SoakWindow : Window
{
    readonly SoakDriver _driver;

    public SoakWindow(SoakDriver driver)
    {
        _driver = driver;
        doCloseX = false;
        closeOnAccept = false;
        closeOnCancel = false;
        resizeable = false;
        draggable = false;
        absorbInputAroundWindow = false;
        drawShadow = false;
        focusWhenOpened = false;
        optionalTitle = null;
    }

    public override Vector2 InitialSize => new Vector2(SoakSettings.WindowWidth, SoakSettings.WindowHeight);

    public override void DoWindowContents(Rect inRect)
    {
        if (Event.current == null || Event.current.type != EventType.Repaint)
            return;
        try
        {
            _driver.RunRepaint(inRect);
        }
        catch (Exception ex)
        {
            _driver.Failure = ex.ToString();
            _driver.Paused = true;
        }
    }
}

static class SoakCounters
{
    public static int Mounted;
    public static int Unmounted;

    public static void Reset()
    {
        Mounted = 0;
        Unmounted = 0;
    }
}

class SoakView : View
{
    public override void OnMount() => SoakCounters.Mounted++;

    public override void OnUnmount() => SoakCounters.Unmounted++;

    public override Widget Clone()
    {
        var clone = new SoakView();
        clone.CloneMembersFromDefinition(this);
        return clone;
    }
}

class SoakProbeBehavior : Behavior<float>
{
    public static long UpdateCalls;

    public override void Activate()
    {
        if (State == Lifecycle.Active)
            return;
        State = Lifecycle.Active;
        StartUpdating();
    }

    public override void Update(float deltaTime) => UpdateCalls++;

    public override void UnionWith(Behavior source) { }

    public override bool SemEquals(Behavior other) => other is SoakProbeBehavior;

    public override Behavior<float> Clone() => new SoakProbeBehavior();
}

sealed class SoakWitness
{
    public int Series;
    public string Name;
    public WeakReference Ref;
}

sealed class SoakDriver
{
    public bool Paused = true;
    public bool Finished;
    public string Failure;
    public int PendingSeriesIndex = -1;
    public int Series;
    public int InSeries;
    public int TotalCycles;
    public readonly List<SoakWitness> Witnesses = new();

    public void RunRepaint(Rect rect)
    {
        if (Paused)
            return;
        var index = TotalCycles;
        var witness = InSeries == 0 || InSeries == SoakSettings.CyclesPerSeries - 1;
        var key = $"soak:{index}";
        SoakCycle.Run(key, rect, index, witness, Series + 1, Witnesses);
        TotalCycles++;
        InSeries++;
        if (InSeries >= SoakSettings.CyclesPerSeries)
        {
            InSeries = 0;
            Series++;
            PendingSeriesIndex = Series;
            Paused = true;
        }
    }

    public static int CountAliveWitnesses(List<SoakWitness> witnesses, int maxSeries)
    {
        var alive = 0;
        foreach (var witness in witnesses)
        {
            if (witness.Series > maxSeries)
                continue;
            if (witness.Ref.IsAlive)
                alive++;
        }
        return alive;
    }
}

static class SoakCycle
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void Run(
        string key,
        Rect rect,
        int step,
        bool witness,
        int series,
        List<SoakWitness> witnesses
    )
    {
        var probe = new SoakProbeBehavior();
        var title = new StaticBehavior<string> { Target = $"Soak step {step}" };
        var root = BuildRoot(step, RowCount, title, probe);
        FVUI.Render(key, rect, root);
        var engine = FVUI.GetEngine(key);
        Assert.NotNull(engine, "soak engine missing after open");
        Assert.Equal(RowCount + 2, engine.GetLayoutResults().Count, "soak open layout count");
        var mountedRoot = engine.GetRoot();
        Assert.NotNull(mountedRoot, "soak root instance missing");
        var mountedProbe = (SoakProbeBehavior)((IPropertyRef<float>)mountedRoot.GetProperty("Rotate")).Get();
        Assert.NotNull(mountedProbe, "soak mounted probe behavior missing");
        Assert.Equal(Behavior.Lifecycle.Active, mountedProbe.State, "soak mounted probe not active");

        var changedTitle = new StaticBehavior<string> { Target = $"Soak step {step + 1}" };
        var changed = BuildRoot(step + 1, RowCount + 1, changedTitle, probe);
        FVUI.Render(key, rect, changed);
        Assert.Equal(RowCount + 3, engine.GetLayoutResults().Count, "soak changed layout count");
        var titleLabel = engine.GetInstanceByKey("title");
        Assert.NotNull(titleLabel, "soak title label missing");
        var mountedTitle = (Behavior<string>)((IPropertyRef<string>)titleLabel.GetProperty("Content")).Get();
        Assert.NotNull(mountedTitle, "soak mounted title behavior missing");
        Assert.Equal(Behavior.Lifecycle.Active, mountedTitle.State, "soak mounted title not active");

        var engineRef = witness ? new WeakReference(engine) : null;
        var probeRef = witness ? new WeakReference(mountedProbe) : null;
        var titleRef = witness ? new WeakReference(mountedTitle) : null;

        Assert.True(FVUI.Release(key), "soak release must find engine");
        Assert.Null(FVUI.GetEngine(key), "soak engine still registered after close");
        Assert.Equal(Behavior.Lifecycle.Inactive, mountedProbe.State, "soak probe not reset");
        Assert.Equal(Behavior.Lifecycle.Inactive, mountedTitle.State, "soak title behavior not reset");
        var before = SoakProbeBehavior.UpdateCalls;
        mountedProbe.Target = 1f;
        FlexVerseRoot.Instance.BehaviorUpdater.Update(1f / 60f);
        Assert.Equal(before, SoakProbeBehavior.UpdateCalls, "released probe was still updated");
        if (witness)
        {
            witnesses.Add(new SoakWitness { Series = series, Name = "probe", Ref = probeRef });
            witnesses.Add(new SoakWitness { Series = series, Name = "title", Ref = titleRef });
            witnesses.Add(new SoakWitness { Series = series, Name = "engine", Ref = engineRef });
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static SoakView BuildRoot(
        int step,
        int count,
        StaticBehavior<string> title,
        Behavior<float> rotate
    )
    {
        var children = new WidgetList
        {
            new Label
            {
                Key = "title",
                Content = title,
                Width = 100f.Percent(),
                Height = 22f.Point(),
                TextWrap = false,
                TextAlign = TextAnchor.MiddleLeft,
                Color = Color.white,
            },
        };
        for (var i = 0; i < count; i++)
        {
            children.Add(
                new Label
                {
                    Key = $"row-{i}",
                    Content = $"Soak {step} row {i:D2}",
                    Width = 100f.Percent(),
                    Height = 18f.Point(),
                    TextWrap = false,
                    TextAlign = TextAnchor.MiddleLeft,
                    Color = (i % 2 == 0) ? Color.white : new Color(0.8f, 0.85f, 0.9f, 1f),
                }
            );
        }
        return new SoakView
        {
            Key = "root",
            Width = 100f.Percent(),
            Height = 100f.Percent(),
            PaddingAll = 14f.Point(),
            FlexDirection = FlexDirections.Column,
            BackgroundColor = new Color(0.07f, 0.08f, 0.11f, 1f),
            Rotate = rotate,
            Children = children,
        };
    }
}
