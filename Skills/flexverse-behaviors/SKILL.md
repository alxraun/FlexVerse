---
name: flexverse-behaviors
description: Build reactive models, animations and timelines with FlexVerse in RimWorld. Use for FVP properties, behavior replacement, subscriptions and derived values.
---

# FlexVerse Behaviors

- Import `FlexVerse`. A `Behavior<T>` holds a value over time. Read `Value` for the current result. For motion, set `Target` to redirect the current behavior or assign a new behavior to change the motion.
- Start with [FVP](#fvp) and [Behavior](#behavior). Use [Static](#staticbehavior) for immediate changes, [Tween](#tweenbehavior) for a duration, [Spring](#springbehavior) for a moving target and [Keyframes](#keyframebehavior) for an authored path.
- Use [Computed](#computedbehavior) to derive a value and [Effect](#effectbehavior) to act on changes. A [Sequence](#sequencebehavior) controls one value. A [Timeline](#timelinebehavior) coordinates multiple properties and actions.
- Durations and keyframe times use seconds. Factory signatures expand shared parameter groups in braces.
- Examples show independent members of partial models. Omitted reactive inputs and outputs are `[FVP]` properties. Call `Initialize()` once where shown. The [batch example](#batch-processing) combines these patterns in a complete model.

## FVP

### API

```text
[FVP] public Behavior<T> Name { get; set; }
Refs.Name                IPropertyRef<T>    Get() → Behavior<T>, Set(Behavior<T> value)
Refs["Name"]             IPropertyRef       Get() → Behavior, Set(Behavior value)
Changing, Changed        Action             events on the property reference
Bind.Name                BindRef            current behavior events
Watch.Name               WatchRef           events across replacements
ReleaseFvp()             void
```

### Semantics

- Use auto-properties on a `partial` class. The source generator supplies refs and lifecycle code. The weaver redirects the accessors. Ordinary models accept concrete slots such as `TimelineBehavior` without a parameterless constructor.
- The first reactive access activates initialized slots. `Initialize()` in examples is an explicit model method. Assigning a new behavior activates it and releases the old one.
- `Refs` addresses the slot. `Bind` detaches on replacement. `Watch` follows replacements. Subscribe after assignment when binding a specific run.
- Assigning `null` clears the slot. `NullBehavior.Instance` is a shared no-op for an untyped `Behavior` slot such as an optional effect. For a typed slot, use `Static.Value<T>(default)` when readers need a behavior.
- `ReleaseFvp()` is idempotent and terminal. Later reactive access throws `ObjectDisposedException`. See [widget hosting](../flexverse-widgets/SKILL.md#fvui) for model ownership.

### Examples

#### Own an immediate value

```csharp
public partial class CounterModel
{
    [FVP]
    public Behavior<int> Count { get; private set; } = 0;

    public void Increment() => Count.Target++;
}
```

## Behavior

### API

```text
Behavior
  State                       Behavior.Lifecycle    Inactive | Active
  IsUpdating                  bool
  OnActivate, OnStart, OnComplete, OnReset          Action
  OnUpdate                    Action<float>
  SemEquals(Behavior other) → bool
  UnionWith(Behavior source), Activate(), Update(float deltaTime), Reset() → void
  CloneUntyped() → Behavior
Behavior<T>
  Value, Target               T
  Clone() → Behavior<T>

{hooks} optional factory parameters in order, all default to null
  Action onActivate, Action<float> onUpdate, Action onStart, Action onComplete, Action onReset
```

### Semantics

- Standalone [FVP](#fvp) models run without `FVUI`. Unity drives `FlexVerseRoot.Instance.BehaviorUpdater.Update(Time.deltaTime)`. Managed behaviors subscribe on start and unsubscribe on completion. Offline model tests need an initialized runtime and explicit updater ticks.
- `State == Active` can coexist with `IsUpdating == false`. An idle behavior can start another cycle. `OnComplete` can also signal interruption.
- For non-null assignments, `old.SemEquals(next)` keeps the existing instance. Otherwise `next.UnionWith(old)` transfers state according to the incoming type. A delegate stored in a static behavior uses delegate equality. Fresh captures can defeat equality.
- Sharing a behavior shares state. `Clone()` separates execution but may share dependencies and closures. Releasing the last owner resets the behavior and clears subscriptions.

### Examples


#### RetargetAndHandoff

```csharp
[FVP]
private Behavior<float> Motion { get; set; } = Spring.State(0f);

private void HandleRetarget(float target) => Motion.Target = target;

private void HandleTween(float target) => Motion = Animate.To(target, 0.4f);

private void HandleReplay(float target) => Motion = Animate.FromTo(0f, target, 0.4f);
```

#### EquivalentConfiguration

```csharp
[FVP]
private Behavior<int> Count { get; set; } = 0;

public void Initialize()
{
    Count = Static.Value(5);
    Count = Static.Value(5); // SemEquals keeps the first instance.
}
```

#### SharedOwnership

```csharp
[FVP]
private Behavior<float> Primary { get; set; } = Spring.State(0f);

[FVP]
private Behavior<float> Backup { get; set; }

public void Initialize() => Backup = Primary;

public void Detach()
{
    Primary = Static.Value(0f);
    Backup.Target = 1f;
}
```

Replacing `Primary` leaves the spring active because `Backup` still owns it.

#### IndependentPlans

```csharp
[FVP]
private Behavior<float> Left { get; set; }

[FVP]
private Behavior<float> Right { get; set; }

public void Initialize()
{
    var plan = Group.Sequence<float>(Animate.FromTo(0f, 0.4f, 0.2f), Spring.To(1f));
    Left = plan.Clone();
    Right = plan.Clone();
    Right.Target = 2f; // Its own chain, its own child Behaviors.
}
```

#### ClonedComputation

```csharp
[FVP]
private Behavior<float> Ratio { get; set; }

[FVP]
private Behavior<float> RatioCopy { get; set; }

public void Initialize()
{
    Ratio = Group.Combine(
        Current,
        Maximum,
        (current, maximum) => maximum > 0f ? (float)current / maximum : 0f
    );
    RatioCopy = Ratio.Clone(); // A separate cache; shared Current and Maximum.
}
```

#### RebuildBorrowedDependencies

```csharp
[FVP]
private Behavior<float> Source { get; set; }

private void HandleSourceChange()
{
    Source = Spring.To(Destination.Value);
    Caption = Source.Select(value => $"{value:P0}");
    Notify = Effect.Create(() => OnSample.Value?.Invoke(Source.Value), Source);
}
```

## StaticBehavior

### API

```text
Static.Value<T>(T value, {hooks}) → Behavior<T>
Static.Value<T>(T value, float duration, {hooks}) → Behavior<T>
Static.Wait<T>(float duration, {hooks}) → Behavior<T>
StaticBehavior<T>.Duration    float    0
```

### Semantics

- Assigning a plain `T` creates a static behavior. Changing its active `Target` updates `Value` immediately. Repeating the same target has no effect.
- Without a hold, activation does not fire `OnComplete`. A target change fires `OnUpdate(1f)`.
- A positive `Duration` holds the value for that many seconds. Changing `Target` preserves the timer. Assigning a positive `Duration` restarts it.
- `Static.Wait<T>` inherits the previous target when used as a [sequence](#sequencebehavior) stage.

### Examples


#### ReactiveCounter

```csharp
[FVP]
private Behavior<int> Count { get; set; } = 0;

[FVP]
private Behavior<string> Caption { get; set; }

public void Initialize() => Caption = Count.Select(count => $"Processed: {count}");

private void HandleStep() => Count.Target++;
```

#### LiveConstraint

```csharp
[FVP]
private Behavior<float> Limit { get; set; } = 80f;

public void Initialize()
{
    Bounded = Group.Combine(Input, Limit, (input, limit) => Mathf.Min(input, limit));
    Following = Effect.Create(() => Motion.Target = Bounded.Value, Bounded);
}

private void HandleLimitChange(float limit) => Limit.Target = limit;
```

#### TimedProtocol

```csharp
[FVP]
private Behavior<string> Status { get; set; }

public void Initialize()
{
    Status = Group.Sequence<string>(
        Static.Value("Preparing", 0.4f),
        Static.Value("Recording", 1.2f),
        Static.Value("Done", 0.2f)
    );
}
```

#### RenewableCountdown

```csharp
[FVP]
private StaticBehavior<int> Window { get; set; } = new() { Target = 0 };

public void Initialize()
{
    Watch.Window.OnUpdate += progress =>
        Remaining.Target = Mathf.Max(0, Mathf.CeilToInt(Window.Duration * (1f - progress)));
    Watch.Window.OnComplete += () => OnTimeout.Value?.Invoke();
}

private void HandleActivity() => Window.Duration = 5f;
```

#### CaptureSettledTarget

```csharp
[FVP]
private Behavior<float> Motion { get; set; }

private void HandleHold()
{
    Motion = Spring.To(1f, tension: 55f, friction: 14f);
    Bind.Motion.OnComplete += () => Motion = Static.Wait<float>(0.4f);
}
```

Static.Wait receives the reached target through the slot replacement and holds it.

#### CheckpointAndDelta

```csharp
[FVP]
private Behavior<float> Checkpoint { get; set; } = 0f;

private void HandleConfirm() => Checkpoint.Target = Signal.Value;

[FVP]
private Behavior<float> Delta { get; set; }

public void Initialize() =>
    Delta = Group.Combine(Signal, Checkpoint, (signal, checkpoint) => signal - checkpoint);
```

## ComputedBehavior

### API

```text
Return type for all factories: ComputedBehavior<R>
Behavior<T>.Select(Func<T,R> selector)
Group.Combine(Behavior<A> first, Behavior<B> second, Func<A,B,R> combiner)
Group.Combine(Behavior<A> first, Behavior<B> second, Behavior<C> third, Func<A,B,C,R> combiner)
Group.Combine(Behavior<A> first, Behavior<B> second, Behavior<C> third, Behavior<D> fourth, Func<A,B,C,D,R> combiner)
Group.Combine<R>(Func<R> computer, params Behavior[] dependencies)
new ComputedBehavior<R>(Func<R> computer, params Behavior[] dependencies)
Dependencies    IReadOnlyList<Behavior>
```

### Semantics

- Use a pure selector. The parameterless form requires an explicit list of all dependencies.
- Dependencies are borrowed instances. Keep intermediate computations in [reactive properties](#fvp). Rebuild the graph when replacing a source.
- `SemEquals` compares the computation delegate and ordered dependency identities. `Select` and typed `Combine` wrap the selector in a closure, so rebuilding can replace the computation even with the same selector.
- An update invalidates the cache. `OnComplete` can fire before the next `Value` read recomputes it. `Target` does not drive computation. Writing `Value` lasts until invalidation.

### Examples


#### Projection

```csharp
[FVP]
private Behavior<int> Count { get; set; } = 0;

[FVP]
private Behavior<string> Report { get; set; }

public void Initialize() => Report = Count.Select(count => $"Processed: {count}");
```

#### DerivedProgress

```csharp
[FVP]
private Behavior<int> Completed { get; set; } = 0;

[FVP]
private Behavior<int> Total { get; set; } = 8;

[FVP]
private Behavior<float> Ratio { get; set; }

[FVP]
private Behavior<string> Caption { get; set; }

public void Initialize()
{
    Ratio = Group.Combine(
        Completed,
        Total,
        (completed, total) => total > 0 ? (float)completed / total : 0f
    );
    Caption = Ratio.Select(ratio => $"Completed: {ratio:P0}");
}

private void HandleStep() => Completed.Target = Math.Min(Completed.Value + 1, Total.Value);
```

#### ReactiveFiltering

```csharp
[FVP]
private Behavior<string[]> Filtered { get; set; }

[FVP]
private Behavior<int> MatchCount { get; set; }

public void Initialize()
{
    Filtered = Group.Combine(
        Names,
        Query,
        (names, query) =>
            names
                .Where(name => name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToArray()
    );
    MatchCount = Filtered.Select(names => names.Length);
}
```

#### AnimatedSelection

```csharp
[FVP]
private Behavior<float> Cursor { get; set; }

[FVP]
private Behavior<string> Preview { get; set; }

[FVP]
private Behavior Reporting { get; set; }

public void Initialize()
{
    Cursor = Group.Sequence<float>(Animate.FromTo(0f, 3f, 0.6f), Spring.To(1f));
    Preview = Group.Combine(
        Cursor,
        Names,
        (cursor, names) =>
            names.Length == 0
                ? ""
                : names[Mathf.Clamp(Mathf.RoundToInt(cursor), 0, names.Length - 1)]
    );
    Reporting = Effect.Create(() => OnPreview.Value?.Invoke(Preview.Value), Preview);
}
```

#### FourInputGeometry

```csharp
[FVP]
private Behavior<Vector2> Anchor { get; set; }

public void Initialize() => Anchor = Group.Combine(Size, Padding, Point, Offset, ComputeAnchor);

private Vector2 ComputeAnchor(Vector2 size, float padding, Vector2 point, Vector2 offset) =>
    new Vector2(
        padding + Mathf.Max(0f, size.x - padding * 2f) * point.x,
        padding + Mathf.Max(0f, size.y - padding * 2f) * point.y
    ) + offset;
```

#### ConditionalDependencies

```csharp
[FVP]
private Behavior<float> EffectiveValue { get; set; }

public void Initialize()
{
    // Both branches are observed explicitly, regardless of the current mode.
    EffectiveValue = new ComputedBehavior<float>(
        () => Expanded.Value ? Detailed.Value : Summary.Value,
        Expanded,
        Detailed,
        Summary
    );
}
```

## EffectBehavior

### API

```text
Effect.Create() → EffectBehavior
Effect.Create(Action effectCallback) → EffectBehavior
Effect.Create(Action effectCallback, params Behavior[] dependencies) → EffectBehavior
Effect.Create(Action effectCallback, EffectTrigger trigger, params Behavior[] dependencies) → EffectBehavior
EffectCallback    Action
Dependencies      Behavior[]
Trigger           EffectTrigger    OnActivate | OnUpdate
EffectTrigger     flags            None, OnActivate, OnUpdate, OnComplete
```

### Semantics

- By default the callback runs on the effect’s own activation and on dependency updates. Combine `EffectTrigger.OnActivate`, `OnUpdate` and `OnComplete` with `|`.
- Only the first trigger per Unity frame runs. Later triggers in that frame are dropped.
- Keep the effect in a [reactive property](#fvp). It observes specific instances and leaves their activation and updates to their owners.
- Assign `Dependencies` or `Trigger` to change subscriptions. For a derived value, use [ComputedBehavior](#computedbehavior).

### Examples


#### ExternalNotification

```csharp
[FVP]
private Behavior Notify { get; set; }

public void Initialize() =>
    Notify = Effect.Create(
        () => OnMode.Value?.Invoke(Mode.Value),
        EffectTrigger.OnUpdate,
        Mode
    );
```

#### ArmedThreshold

```csharp
[FVP]
private Behavior Alarm { get; set; }

public void Initialize() => Alarm = Effect.Create(HandleThreshold, Armed, Level, Limit);

private void HandleThreshold()
{
    if (!Armed.Value || Level.Value < Limit.Value)
        return;
    Armed.Target = false;
    OnAlarm.Value?.Invoke();
}
```

#### ComputedRouting

```csharp
[FVP]
private Behavior<float> Desired { get; set; }

public void Initialize()
{
    Desired = Group.Combine(
        Requested,
        Bounds,
        (requested, bounds) => Mathf.Clamp(requested, bounds.x, bounds.y)
    );
    Routing = Effect.Create(ApplyDesired, Desired);
}

private void ApplyDesired()
{
    Position.Target = new Vector2(Desired.Value, 0f);
    Tint.Target = Desired.Value > 0f ? Color.cyan : Color.gray;
}
```

Initialize `Position` with `Spring.State(Vector2.zero)` and `Tint` with `Animate.State(Color.gray)`.

#### SwitchObservedSource

```csharp
[FVP]
private EffectBehavior Follow { get; set; } = Effect.Create();

public void SelectSource()
{
    Behavior<float> source = Manual.Value ? Knob : Program;
    Follow.EffectCallback = () => Motion.Target = source.Value;
    Follow.Dependencies = new Behavior[] { source };
    Follow.Trigger = EffectTrigger.OnUpdate | EffectTrigger.OnComplete;
}
```

#### RevisionStartsBatch

```csharp
[FVP]
private Behavior Reaction { get; set; }

public void Initialize() =>
    Reaction = Effect.Create(HandleRevision, EffectTrigger.OnUpdate, Revision);

private void HandleRevision() =>
    Playback = Timeline.Create(
        Timeline.While(
            () => Pending.Value > 0,
            Timeline.Sequence(
                Timeline.Call(() => OnStep.Value?.Invoke()),
                Timeline.Call(() => Pending.Target--),
                Timeline.Wait(0.1f)
            )
        )
    );
```

#### SampleProfileOnCompletion

```csharp
[FVP]
private Behavior<float> Profile { get; set; }

[FVP]
private Behavior Sampling { get; set; }

public void Initialize()
{
    Profile = Animate.Keyframes<float>(
        0.8f,
        new() { Time = 0.2f, Value = 1f },
        new() { Time = 0.8f, Value = 0.4f }
    );
    Sampling = Effect.Create(
        () => OnSample.Value?.Invoke(Profile.Value),
        EffectTrigger.OnComplete,
        Profile
    );
}
```

## TweenBehavior

### API

```text
Animate.To<T>(T target, {timing}) → TweenBehavior<T>
Animate.From<T>(T value, {timing}) → TweenBehavior<T>
Animate.FromTo<T>(T value, T target, {timing}) → TweenBehavior<T>
Animate.State<T>(T value, {timing}) → TweenBehavior<T>
{timing}  float duration = 1f, float? minDuration = null, float? maxDuration = null,
          EasingFunction easing = null, {hooks}
          or float duration, EasingFunction easing
Duration, MinDuration, MaxDuration    float
Easing                                EasingFunction    Easing.Linear

EasingFunction(float progress) → float
Easing.Linear
Easing.{Quad,Cubic,Sine,Back,Circ,Expo,Elastic,Quart,Quint}Ease{In,Out,InOut}
```

### Semantics

- `To` starts at the previous `Value`. `From` moves toward the previous `Target`. `State` starts at rest.
- Changing `Target`, `Value` or `Duration` during motion restarts progress from the current value.
- Both duration bounds default to `duration`. Widen the bounds to allow travel time to vary with distance.
- `OnUpdate` receives eased progress. Back and Elastic easing can exceed the 0–1 range.
- Use `int`, `float`, `Vector2`, `Color` or numeric `Length` values with matching units.
- `Easing` exposes static delegates, e.g. `Easing.BackEaseOut`. The layout enum overloads of `Animate.State` for `FlexDirections`, `Align`, `Justify` and `Wrap` throw `NotImplementedException`.

### Examples


#### SpeedAwareRetarget

```csharp
[FVP]
private Behavior<Vector2> Position { get; set; } =
    Animate.State(Vector2.zero, duration: 0.6f, minDuration: 0.05f, maxDuration: 2f);

private void UpdateDestination(Vector2 point) => Position.Target = point;
```

#### ScrubbableClock

```csharp
[FVP]
private Behavior<float> Angle { get; set; }

[FVP]
private Behavior<float> Amplitude { get; set; }

[FVP]
private Behavior<float> Clock { get; set; } = Animate.FromTo(0f, 1f, 2f);

public void Initialize()
{
    Angle = Clock.Select(phase => phase * 360f);
    Amplitude = Clock.Select(phase => Mathf.Sin(phase * Mathf.PI));
}

private void HandleSeek(float phase) => Clock.Value = phase;
```

#### ComplementaryCrossfade

```csharp
[FVP]
private Behavior<float> FirstGain { get; set; }

[FVP]
private Behavior<float> SecondGain { get; set; }

[FVP]
private Behavior<float> Blend { get; set; } = Animate.State(0f, 0.4f, Easing.SineEaseInOut);

public void Initialize()
{
    FirstGain = Blend.Select(t => t);
    SecondGain = Blend.Select(t => 1f - t);
}

private void FadeToFirst() => Blend.Target = 1f;
```

#### StateDrivenColor

```csharp
[FVP]
private Behavior<Color> Tint { get; set; } = Animate.State(Color.gray, 0.25f);

[FVP]
private Behavior Following { get; set; }

public void Initialize() =>
    Following = Effect.Create(
        () => Tint.Target = Alarm.Value ? WarningColor.Value : Color.gray,
        Alarm,
        WarningColor
    );
```

#### TwoSpeedRoute

```csharp
[FVP]
private Behavior<Vector2> Travel { get; set; }

public void Start()
{
    Travel = Group.Sequence<Vector2>(
        Animate.To(Corner.Value, 0.2f, Easing.CubicEaseOut),
        Animate.To(Destination.Value, 0.6f, Easing.SineEaseInOut)
    );
    Travel.Target = NewDestination.Value; // The shared target adapts both segments.
}
```

## SpringBehavior

### API

```text
Spring.To<T>(T targetValue, {spring}) → Behavior<T>
Spring.From<T>(T startValue, {spring}) → Behavior<T>
Spring.FromTo<T>(T startValue, T targetValue, T initialVelocity, {spring}) → Behavior<T>
Spring.State<T>(T value, {spring}) → Behavior<T>
{spring}  float tension = 300f, float friction = 26f, float mass = 1f,
          float restThreshold = 0.001f, {hooks}
SpringBehavior<T>
  Tension, Friction, Mass, RestThreshold    float
  InitialVelocity                            T
```

### Semantics

- `To` starts at the previous `Value`. `From` moves toward that same `Value`. `State` starts at rest.
- Changing `Target` preserves velocity. Replacing the spring discards its velocity. Configure spring settings before activation.
- `OnUpdate` receives `0f`. Read `Value` for the current position.
- Use `int`, `float`, `Vector2` or `Color`. For smooth [layout motion](../flexverse-widgets/SKILL.md#layout), [project](#computedbehavior) a `float` to `Length` with `Select`.

### Examples


#### TrackAndReturn

```csharp
[FVP]
private Behavior<Vector2> Position { get; set; } =
    Spring.State(Vector2.zero, tension: 60f, friction: 14f);

private void Track(Vector2 point) => Position.Target = point;

private void ReturnHome() => Position.Target = Home.Value;
```

#### Impulse

```csharp
[FVP]
private Behavior<Vector2> Position { get; set; } = Spring.State(Vector2.zero);

public void ApplyImpulse()
{
    Position = Spring.FromTo(
        Position.Value,
        Vector2.zero,
        new Vector2(180f, -100f),
        tension: 80f,
        friction: 12f
    );
}
```

#### FollowerNetwork

```csharp
[FVP]
private Behavior Following { get; set; }

public void Initialize() => Following = Effect.Create(UpdateFollowers, Leader, Middle, Bias);

private void UpdateFollowers()
{
    Middle.Target = Leader.Value;
    Tail.Target = Middle.Value * 0.8f + Bias.Value;
}

private void HandleExpand() =>
    Playback = Timeline.Create(
        Timeline.Sequence(
            Timeline.Call(() => Leader.Target = 1f),
            Timeline.WaitUntil(() =>
                !Leader.IsUpdating && !Middle.IsUpdating && !Tail.IsUpdating
            ),
            Timeline.Call(() => OnSettled.Value?.Invoke())
        )
    );
```

#### AuthoredForce

```csharp
[FVP]
private Behavior<Vector2> Position { get; set; } = Spring.State(Vector2.zero);

[FVP]
private Behavior<float> Force { get; set; }

[FVP]
private Behavior Following { get; set; }

public void Initialize()
{
    Force = Animate.Keyframes<float>(
        0.8f,
        new() { Time = 0f, Value = 0f },
        new() { Time = 0.2f, Value = 1f },
        new() { Time = 0.8f, Value = 0f }
    );
    Following = Effect.Create(
        () => Position.Target = new Vector2(Force.Value * 24f, 0f),
        EffectTrigger.OnActivate | EffectTrigger.OnUpdate | EffectTrigger.OnComplete,
        Force
    );
}
```

#### InstantTravel

```csharp
[FVP]
private Behavior<Vector2> Motion { get; set; } = Vector2.zero;

[FVP]
private Behavior<bool> InstantTravel { get; set; } = false;

public void Move()
{
    Motion = InstantTravel.Value
        ? Static.Value(Destination.Value)
        : Spring.To(Destination.Value, tension: 50f, friction: 14f);
}
```

## KeyframeBehavior

### API

```text
Animate.Keyframes<T>(float duration, params Keyframe<T>[] keyframes) → KeyframeBehavior<T>
Keyframe<T>          float Time, T Value, EasingFunction Easing
KeyframeBehavior<T>  float Duration, IReadOnlyList<Keyframe<T>> Keyframes
```

### Semantics

- Set the profile and duration in seconds before activation. Frames are sorted by `Time`. Use `int`, `float`, `Vector2`, `Color` or numeric `Length`.
- Motion to the first frame starts from the incoming value. Between frames, the destination frame controls easing. The default is linear.
- Changing `Target` updates only the last value, preserving intermediate frames and progress.
- `OnUpdate` reports normalized time across the profile. At `Duration` the value snaps to the last frame if needed.

### Examples


#### AnticipationAndOvershoot

```csharp
[FVP]
private Behavior<float> Envelope { get; set; }

private void HandlePlay() =>
    Envelope = Animate.Keyframes<float>(
        0.9f,
        new() { Time = 0f, Value = 0f },
        new() { Time = 0.15f, Value = -0.1f },
        new()
        {
            Time = 0.5f,
            Value = 1.15f,
            Easing = Easing.CubicEaseOut,
        },
        new()
        {
            Time = 0.9f,
            Value = 1f,
            Easing = Easing.SineEaseInOut,
        }
    );
```

#### LiveProfileBlend

```csharp
// Initialize both profiles before combining them.
[FVP]
private Behavior<float> Blend { get; set; } = Animate.State(0f, 0.3f);

[FVP]
private Behavior<float> Mixed { get; set; }

public void Initialize() =>
    Mixed = Group.Combine(
        Envelope,
        Alternate,
        Blend,
        (first, second, blend) => Mathf.LerpUnclamped(first, second, blend)
    );

private void HandleAlternate() => Blend.Target = 1f;
```

#### AdaptivePressure

```csharp
[FVP]
private Behavior<float> Pressure { get; set; }

public void Start(float requestedPressure)
{
    Pressure = Animate.Keyframes<float>(
        0.8f,
        new() { Time = 0f, Value = 80f },
        new() { Time = 0.2f, Value = 48f },
        new() { Time = 0.8f, Value = 160f }
    );
    Pressure.Target = requestedPressure; // Only the final point changes.
}
```

#### AuthoredRouteAndSampling

```csharp
[FVP]
private Behavior<Vector2> Route { get; set; }

[FVP]
private Behavior Sampling { get; set; }

public void Initialize()
{
    Route = Group.Sequence<Vector2>(
        Animate.Keyframes<Vector2>(
            0.7f,
            new() { Time = 0.2f, Value = new Vector2(-12f, -8f) },
            new()
            {
                Time = 0.7f,
                Value = new Vector2(80f, 0f),
                Easing = Easing.CubicEaseOut,
            }
        ),
        Spring.To(Home.Value, tension: 60f, friction: 14f)
    );
    Sampling = Effect.Create(() => OnSample.Value?.Invoke(Route.Value), Route);
}
```

#### RepeatingCharge

```csharp
[FVP]
private TimelineBehavior Playback { get; set; }

public void Start() =>
    Playback = Timeline.Create(
        Timeline.While(
            () => Held.Value,
            Timeline.Set(
                Refs.Energy,
                Animate.Keyframes<float>(
                    1.2f,
                    new() { Time = 0f, Value = 0f },
                    new()
                    {
                        Time = 0.25f,
                        Value = 1f,
                        Easing = Easing.CubicEaseOut,
                    },
                    new() { Time = 1.2f, Value = 0f }
                )
            )
        )
    );
```

## SequenceBehavior

### API

```text
Group.Sequence<T>(params Behavior<T>[] behaviors) → SequenceBehavior<T>
Group.Sequence<T>(IReadOnlyList<Behavior<T>> behaviors) → SequenceBehavior<T>
Group.Sequence<T>(IReadOnlyList<Behavior<T>> behaviors, SequenceStrategy strategy, {hooks}) → SequenceBehavior<T>
Strategy       SequenceStrategy             Proportional
Children       IReadOnlyList<Behavior>      get
Behaviors      IEnumerable<Behavior>        set
SequenceStrategy       float Elasticity    float Anchor    bool Restart
  Proportional         1                   0               true
  FixedOffset          0                   1               true
  LastOnly             0                   0               true
```

### Semantics

- The sequence owns its stages. A stage advances on `OnComplete` or immediately if activation starts no update.
- Changing `Target` preserves the current value. The final stage receives the new target. `Proportional` scales intermediate targets, `FixedOffset` shifts them and `LastOnly` leaves them in place.
- `Proportional` is the default. All presets restart from the first stage on retarget. Set `Restart = false` on a strategy copy to continue from the current stage.

### Examples

The route examples use the `Route` property declared below.

#### ApproachAndDock

```csharp
[FVP]
private SequenceBehavior<Vector2> Route { get; set; }

public void Initialize() =>
    Route = Group.Sequence<Vector2>(
        Animate.To(Approach.Value, 0.4f, Easing.CubicEaseOut),
        Spring.To(Destination.Value, tension: 70f, friction: 14f)
    );
```

#### InteractiveStrategy

```csharp
[FVP]
private SequenceBehavior<Vector2> Route { get; set; } =
    Group.Sequence<Vector2>(Animate.To(Vector2.zero, 0.3f), Spring.To(Vector2.one));

private void HandleTarget(Vector2 destination)
{
    Route.Strategy = new SequenceStrategy
    {
        Elasticity = Elasticity.Value,
        Anchor = Anchor.Value,
        Restart = false,
    };
    Route.Target = destination;
}
```

#### PolicyFromMode

```csharp
[FVP]
private SequenceBehavior<Vector2> Route { get; set; }

public void ConfigureRoute()
{
    // AuthoredStages holds non-executing stage descriptions.
    Route = Group.Sequence<Vector2>(
        AuthoredStages.Value.Select(stage => stage.Clone()).ToArray(),
        ShiftedRoute.Value ? SequenceStrategy.FixedOffset : SequenceStrategy.Proportional
    );
    Route.Target = Destination.Value;
}
```

#### LiveTerminalWithoutReplay

```csharp
[FVP]
private Behavior Following { get; set; }

public void FollowDock()
{
    var policy = SequenceStrategy.LastOnly;
    policy.Restart = false;
    Route.Strategy = policy;
    Following = Effect.Create(() => Route.Target = Dock.Value, Dock);
}
```

After the earlier stages finish, a changing Dock keeps steering the last one; earlier stages do not replay.

#### NestedPowerProfile

```csharp
[FVP]
private Behavior<float> Motion { get; set; }

[FVP]
private Behavior<float> Power { get; set; }

public void Initialize()
{
    Motion = Group.Sequence<float>(
        Animate.Keyframes<float>(
            0.4f,
            new() { Time = 0.1f, Value = -0.1f },
            new() { Time = 0.4f, Value = 1f }
        ),
        Group.Sequence<float>(Animate.To(0.7f, 0.2f), Spring.To(1f))
    );
    Motion.Target = Amplitude.Value;
    Power = Group.Combine(
        Motion,
        Capacity,
        (motion, capacity) => Mathf.Max(0f, motion) * capacity
    );
}
```

#### IndependentFollowers

```csharp
[FVP]
private Behavior<Vector2> Left { get; set; }

[FVP]
private Behavior<Vector2> Right { get; set; }

public void Initialize()
{
    var plan = Group.Sequence<Vector2>(
        Animate.To(Corner.Value, 0.2f),
        Spring.To(Destination.Value)
    );
    Left = plan.Clone();
    Right = plan.Clone();
    Left.Target = LeftDock.Value;
    Right.Target = RightDock.Value;
}
```

## TimelineBehavior

### API

```text
Timeline.Create(ITimelineAction rootAction) → TimelineBehavior
TimelineBehavior.Stop() → void
ITimelineAction.Status    TimelineActionStatus    Ready | Running | Completed | Interrupted
ITimelineAction           Start(), Update(float deltaTime), Stop() → void
                          Clone() → ITimelineAction

All action factories return ITimelineAction
Timeline.Sequence(params ITimelineAction[] actions)
Timeline.Parallel(params ITimelineAction[] actions)
Timeline.Set<T>(IPropertyRef<T> property, Behavior<T> behavior)
Timeline.Set(IPropertyRef property, Behavior behavior)
Timeline.Call(Action callback)
Timeline.Wait(float duration)
Timeline.WaitUntil(Func<bool> predicate)
Timeline.If(Func<bool> condition, ITimelineAction thenAction, ITimelineAction elseAction = null)
Timeline.While(Func<bool> condition, ITimelineAction action)
```

### Semantics

- Assign the result of `Create` to a [reactive property](#fvp) to run it. `Parallel` waits for all branches.
- `Set` assigns a clone and waits for the installed behavior, which may be an equivalent existing instance. An active, idle behavior completes the step immediately.
- Replacing the behavior being awaited interrupts the timeline. `Stop()` leaves installed behaviors and prior side effects in place.
- `OnComplete` also fires on interruption or stop. Record success in a final `Set` or `Call` step.

### Examples

Store `Playback` as a `TimelineBehavior`.

#### TimedStatus

```csharp
[FVP]
private TimelineBehavior Playback { get; set; }

public void Start() =>
    Playback = Timeline.Create(
        Timeline.Sequence(
            Timeline.Set(Refs.Status, "Recording"),
            Timeline.Wait(2f),
            Timeline.Set(Refs.Status, "Done")
        )
    );
```

#### DataAndWarmupJoin

```csharp
[FVP]
private TimelineBehavior Playback { get; set; }

public void Start() =>
    Playback = Timeline.Create(
        Timeline.Sequence(
            Timeline.Parallel(
                Timeline.WaitUntil(() => DataReady.Value),
                Timeline.Set(Refs.Temperature, Animate.FromTo(20f, 80f, 0.4f))
            ),
            Timeline.Call(() => OnReady.Value?.Invoke())
        )
    );
```

#### RetargetAwaitedMotion

```csharp
[FVP]
private TimelineBehavior Playback { get; set; }

private void HandleStart() =>
    Playback = Timeline.Create(
        Timeline.Sequence(
            Timeline.Set(Refs.Position, Spring.To(Destination.Value)),
            Timeline.Call(() => OnArrive.Value?.Invoke())
        )
    );

private void UpdateDestination(Vector2 point) => Position.Target = point;
```

#### CancellationBranch

```csharp
[FVP]
private Behavior<bool> Ready { get; set; }

public void Initialize() =>
    Ready = Group.Combine(Loaded, CancelRequested, (loaded, cancel) => loaded || cancel);

private void HandleApply() =>
    Playback = Timeline.Create(
        Timeline.Sequence(
            Timeline.WaitUntil(() => Ready.Value),
            Timeline.If(
                () => CancelRequested.Value,
                Timeline.Set(Refs.Status, "Cancelled"),
                Timeline.Call(() => OnApply.Value?.Invoke())
            )
        )
    );
```

#### ConfirmedTutorialSteps

```csharp
[FVP]
private TimelineBehavior Playback { get; set; }

public void Start() =>
    Playback = Timeline.Create(
        Timeline.While(
            () => Step.Value < StepCount.Value,
            Timeline.Sequence(
                Timeline.Call(() => OnShowStep.Value?.Invoke(Step.Value)),
                Timeline.WaitUntil(() => Confirmed.Value),
                Timeline.Set(Refs.Confirmed, false),
                Timeline.Call(() => Step.Target++)
            )
        )
    );
```

#### ObservationScope

```csharp
[FVP]
private Behavior Observation { get; set; }

private void HandleBegin()
{
    Observation = Effect.Create(() => OnProgress.Value?.Invoke(Completed.Value), Completed);
    Playback = Timeline.Create(
        Timeline.Sequence(
            Timeline.Call(() => OnBegin.Value?.Invoke()),
            Timeline.WaitUntil(() => Finished.Value),
            Timeline.Call(() => Observation = NullBehavior.Instance)
        )
    );
}

private void HandleCancel()
{
    Playback.Stop();
    Observation = NullBehavior.Instance;
}
```

## Batch processing

Combine a derived progress value with a timeline. Supply the steps, call `Initialize()` before `Run` and release the model when finished.

### Examples

#### Execute a batch

```csharp
public partial class BatchFlow
{
    [FVP]
    public Behavior<int> Completed { get; private set; } = 0;

    [FVP]
    public Behavior<int> Total { get; private set; } = 0;

    [FVP]
    public Behavior<bool> Running { get; private set; } = false;

    [FVP]
    public Behavior<float> Progress { get; private set; }

    [FVP]
    private TimelineBehavior Playback { get; set; }

    public void Initialize() =>
        Progress = Group.Combine(
            Completed,
            Total,
            (completed, total) => total > 0 ? (float)completed / total : 0f
        );

    public void Run(IReadOnlyList<Action> steps)
    {
        Completed.Target = 0;
        Total.Target = steps.Count;
        Running.Target = true;
        Playback = Timeline.Create(
            Timeline.Sequence(
                Timeline.While(
                    () => Completed.Value < steps.Count,
                    Timeline.Sequence(
                        Timeline.Call(() => steps[Completed.Value]()),
                        Timeline.Call(() => Completed.Target++)
                    )
                ),
                Timeline.Set(Refs.Running, false)
            )
        );
    }

    public void Stop()
    {
        Playback?.Stop();
        Running.Target = false;
    }
}
```
