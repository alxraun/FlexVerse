---
name: flexverse-widgets
description: Build or modify declarative RimWorld UI with FlexVerse. Use for IMGUI hosting, widget composition, layout, input, controls and reactive UI state.
---

# FlexVerse Widgets

- Import `FlexVerse`. Pass a root widget and a stable key to [FVUI](#fvui). Build the tree from [widgets](#widget), arrange them with [layout](#layout) and handle [input](#input) where the action belongs.
- Use [View](#view) for surfaces, [Label](#label) and [Image](#image) for content, and [Button](#button) for actions. Edit values with [Checkbox](#checkbox), [TextField](#textfield), [HorizontalSlider](#horizontalslider) or [AreaSlider](#areaslider). Choose [ScrollView](#scrollview) for lists and [CanvasView](#canvasview) for pan and zoom.

## Reactive properties

- Declare custom widgets as partial classes with annotated auto-properties. Enable the source generator and IL weaver in the consuming project.
- Property tables give the name, `T` in `Behavior<T>` and the initial value on a mounted widget. Ordinary members and state are marked separately. Brace groups expand into individual names.
- `Widget` supplies [layout](#layout) and [input](#input). `Tooltip`, `Disabled` and `OnClick` belong only to the widgets that list them. Wrap lambdas and method groups in `new Action(...)`, `new Action<T>(...)` or the matching `Func`.
- A plain value assigned to `Behavior<T>` becomes an immediate behavior. Read `Value` for the current result. Set `Target` on owned state to change it. Assign a different behavior to change how it evolves.
- Use `[Prop]` for inputs, `[State]` for local values and `[Context]` for shared ancestor values. A controlled input proposes edits through `OnValueChange`. The owner accepts an edit by updating its state.
- Derive display values with `Select` or `Group.Combine`. Keep these functions pure. Store `Effect.Create` in state for side effects. An effect can run once per frame.
- Use `Animate.To` for timed transitions, `Spring.State` for repeated retargeting and `Timeline.Create` for coordinated actions. The [Behaviors skill](../flexverse-behaviors/SKILL.md) covers replacement and lifecycle details.

## Widget

### API

```text
[Prop] public Behavior<string> Title { get; set; } = "";
[State] private Behavior<int> Count { get; set; } = 0;
[Context] public Behavior<Color> Accent { get; set; }

Key                   object              null (ordinary property)
Children              WidgetList          empty
LifecycleState        Widget.Lifecycle    Definition | Instance (read-only)
Mount, Unmount        Action              events
GetProperty(string key) → IPropertyRef
Refs.Name.Get(), Refs.Name.Set(value), Refs["Name"], Bind.Name, Watch.Name

Virtual hooks
  OnMount(), OnUnmount(), OnGUI(Rect calculatedRect) → void
  BuildRenderTree() → IEnumerable<Widget>
  BeginChildrenGUI(Rect calculatedRect, Rect viewport) → ChildrenGuiSpace
  EndChildrenGUI() → void

Generator defaults for [Prop], [State], [Context]
Read site                            Replacement           Behavior.OnUpdate
BuildRenderTree: pass property       reconcile children    —
BuildRenderTree: read property.Value reconcile children    reconcile children
MeasureFunc: read property           mark layout dirty     mark layout dirty
```

### Semantics

- A declaration and its mounted instance are separate objects. Matching sibling key and type preserve state while props update. Unkeyed rows use position. Give reorderable rows stable, unique keys.
- `BuildRenderTree` runs on initial child construction and child reconciliation. A call to `FVUI.Render` alone does not force a rebuild. Keep builds free of side effects. Create persistent graphs in `OnMount` and release owned models in `OnUnmount`.
- Dependency inference is static. It follows same-type nonvirtual instance helpers, skips lambda bodies in `BuildRenderTree` and does not track reads through arbitrary objects. Explicit `ReconcileOnSet`, `ReconcileOnUpdate`, `MarkDirtyOnSet` and `MarkDirtyOnUpdate` override inference. Plain `[FVP]` slots do not infer widget signals.
- A `SemEquals` match retains the old behavior. Delegates with the same target and method can compare equal. Fresh closures and rebuilt `Select` or typed `Group.Combine` projections can cause replacement. Rebuild projections of replaceable props when needed. `Bind` follows the current instance only. `Watch` follows replacements.
- For `[Context]`, a declaration initializer defines a provider; `null`, `default`, `default()` and an omitted initializer leave a consumer. Declare consumers as `Behavior<T>` or `Behavior`; concrete consumer property types report FV0003 with a suggested replacement. Providers with an initializer may keep concrete behavior types such as `TweenBehavior<T>` or `EffectBehavior`. Providers and consumers are keyed by property name and context type `T`, and a consumer binds to the nearest compatible ancestor provider. Without a provider the consumer gets a fresh `StaticBehavior<T>` with `default(T)`. Put custom defaults on an outer provider. Assigning the property on a mounted instance registers a provider for descendants, releases its consumer binding and rebinds descendants.
- Widget initialization assigns `def.{Prop} ?? fallback`: a declaration initializer is the fallback expression (cast to the property type); without one, `Behavior<T>` falls back to `StaticBehavior<T>`, `Behavior` to `NullBehavior.Instance` and a concrete type to `new Concrete()`. An initialized `TimelineBehavior` slot works directly; an uninitialized concrete type needs a parameterless constructor or C# reports the error. Assigning `null` later clears the slot. Ordinary [FVP models](../flexverse-behaviors/SKILL.md#fvp) can declare `TimelineBehavior` directly.
- `OnGUI` receives a drawing rectangle in the current GUI scope. Call `base.OnGUI` to keep native drawing. The renderer scopes `GUI.matrix`. Save and restore any GUI or text state you change in `finally`, including `GUI.color`, `GUI.enabled`, `Text.Font` and `Text.Anchor`.

### Examples

#### Local counter

```csharp
public partial class Counter : View
{
    [State]
    private Behavior<int> Count { get; set; } = 0;

    public override IEnumerable<Widget> BuildRenderTree() =>
        [
            new Button
            {
                Label = Count.Select(n => $"Count: {n}"),
                OnClick = new Action(() => Count.Target++),
            },
        ];
}
```

#### Preserve drafts when unique names change order

```csharp
public partial class DraftRow : View
{
    [Prop]
    public Behavior<string> Title { get; set; }

    [State]
    private Behavior<string> Draft { get; set; } = "";

    public override IEnumerable<Widget> BuildRenderTree() =>
        [
            new Label { Content = Title },
            new TextField
            {
                Value = Draft,
                OnValueChange = new Action<string>(text => Draft.Target = text),
            },
        ];
}

public partial class DraftList : View
{
    [Prop]
    public Behavior<string[]> Names { get; set; } = Array.Empty<string>();

    public override IEnumerable<Widget> BuildRenderTree() =>
        Names.Value.Select(name => new DraftRow { Key = name, Title = name });
}
```

#### Observe replacements and a single animation

`Watch` follows successive fades. `Bind` handles completion of the current fade only.

```csharp
public partial class FadeNotice : View
{
    [State]
    private Behavior<float> Opacity { get; set; } = 1f;

    [Prop]
    public Behavior<Action<float>> Report { get; set; }

    public override void OnMount() =>
        Watch.Opacity.OnUpdate += _ => Report.Value?.Invoke(Opacity.Value);

    public override IEnumerable<Widget> BuildRenderTree() =>
        [
            new Label { Content = "Saved", Color = Opacity.Select(a => new Color(1f, 1f, 1f, a)) },
            new Button { Label = "Replay", OnClick = new Action(Replay) },
        ];

    private void Replay()
    {
        Refs.Opacity.Set(Animate.FromTo(0f, 1f, 0.2f));
        Bind.Opacity.OnComplete += () => Opacity = Animate.To(0f, 0.8f);
    }
}
```

## Layout

### API

```text
ZIndex            int              0
Translate         Vector2          Vector2.zero
Scale             Vector2          Vector2.one
Rotate            float            0f
TransformOrigin   Vector2          Vector2(0.5f, 0.5f)
Direction         Directions       Directions.Inherit
FlexDirection     FlexDirections   FlexDirections.Row
AlignItems        Align            Align.Stretch
AlignSelf         Align            Align.Auto
AlignContent      Align            Align.Stretch
JustifyContent    Justify          Justify.FlexStart
FlexWrap          Wrap             Wrap.NoWrap
Overflow          Overflows        Overflows.Visible
PositionType      PositionTypes    PositionTypes.Relative
Display           Displays         Displays.Flex
FlexGrow          float            0
FlexShrink        float            1
FlexBasis         Length           Length.Auto
Width             Length           Length.Auto
Height            Length           Length.Auto
MinWidth          Length           Length.Undefined
MinHeight         Length           Length.Undefined
MaxWidth          Length           Length.Undefined
MaxHeight         Length           Length.Undefined
AspectRatio       float            float.NaN

Length(float Value, Unit Unit)
Unit             Undefined | Point | Percent | Auto | MaxContent | FitContent | Stretch
Edge             Left | Top | Right | Bottom | Start | End | Horizontal | Vertical | All
MeasureMode      Undefined | Exactly | AtMost
Length           12.Point() | 50.Percent() | Length.Auto | Length.Zero | Length.Undefined
Length edges     default Length.Undefined
  {Margin,Padding,Border}{All,Horizontal,Vertical,Left,Top,Right,Bottom,Start,End}
  Position{Horizontal,Vertical,Left,Top,Right,Bottom,Start,End}

Directions       Inherit | LTR | RTL
FlexDirections   Column | ColumnReverse | Row | RowReverse
Align            Auto | FlexStart | Center | FlexEnd | Stretch | Baseline | SpaceBetween | SpaceAround | SpaceEvenly | Start | End
Justify          Auto | FlexStart | Center | FlexEnd | SpaceBetween | SpaceAround | SpaceEvenly | Stretch | Start | End
Wrap             NoWrap | Wrap | WrapReverse
Overflows        Visible | Hidden | Scroll
PositionTypes    Static | Relative | Absolute
Displays         Flex | None | Contents | Grid
```

### Semantics

- Base defaults are listed above. `View`, `ScrollView` and `CanvasView` start in a column. `Displays.Grid` is an obsolete error hidden from IntelliSense because grid layout is unsupported; assigning numeric value `3` to `YogaNode.Display` throws `NotSupportedException`.
- `ZIndex` orders sibling subtrees. Ties preserve declaration order. Hit testing checks reverse paint order. `Overflows.Hidden` clips descendants to the rectangular padding box even with rounded corners.
- `Translate`, `Rotate` and `Scale` affect rendering and hit testing without moving siblings. `TransformOrigin` is normalized. Tween numeric lengths in matching units. For [spring motion](../flexverse-behaviors/SKILL.md#springbehavior), project a float to `Length`.

### Examples

#### Center a fixed box

```csharp
new View
{
    AlignItems = Align.Center,
    JustifyContent = Justify.Center,
    Children = new WidgetList
    {
        new Label
        {
            Width = 160.Point(),
            Height = 32.Point(),
            Content = "Ready",
        },
    },
}
```

#### Give the title remaining space

```csharp
new View
{
    FlexDirection = FlexDirections.Row,
    AlignItems = Align.Center,
    Children = new WidgetList
    {
        new Label
        {
            Content = "Current task",
            FlexGrow = 1f,
            FlexShrink = 1f,
            TextWrap = false,
            TextOverflow = TextOverflowMode.Ellipsis,
        },
        new Label { Content = "3/8", Width = 48.Point() },
    },
}
```

#### Animate height with a spring

```csharp
public partial class DetailsPanel : View
{
    [State]
    private Behavior<float> Extent { get; set; } = Spring.State(0f);

    public override IEnumerable<Widget> BuildRenderTree() =>
        [
            new Button
            {
                Label = "Details",
                OnClick = new Action(() => Extent.Target = Extent.Target > 0f ? 0f : 64f),
            },
            new View
            {
                Height = Extent.Select(h => Mathf.Max(0f, h).Point()),
                Overflow = Overflows.Hidden,
                Children = new WidgetList { new Label { Content = "No pending jobs" } },
            },
        ];
}
```

## Input

### API

```text
Virtual hooks (FlexEvent e) → void
  OnMouseDown, OnMouseUp, OnMouseClick, OnMouseDrag, OnMouseMove
  OnMouseEnter, OnMouseLeave, OnScrollWheel, OnKeyDown, OnKeyUp

FlexEvent
  NativeEvent                 Event
  Type                        EventType
  Target, CurrentTarget       Widget
  MousePosition, ScrollDelta  Vector2
  Button                      int
  KeyCode                     KeyCode
  Character                   char
  Modifiers                   EventModifiers
  IsPropagationStopped        bool
  StopPropagation(), CapturePointer(), ReleasePointer() → void

Engine.TransformService
  TryToLocal(Widget widget, Vector2 screenPoint, out Vector2 localPoint) → bool
  ToLocal(Widget widget, Vector2 screenPoint) → Vector2
  ToScreen(Widget widget, Vector2 localPoint) → Vector2
  ToScreen(Widget widget) → Rect
```

### Semantics

- `MousePosition` forwards `NativeEvent.mousePosition` in the host IMGUI space. In a widget handler use `Engine.TransformService.TryToLocal(this, e.MousePosition, out var local)`. Missing or singular geometry returns false. Input uses the previous geometry snapshot.
- Events bubble from `Target` through ancestors. `CurrentTarget` identifies each handler. `StopPropagation()` stops bubbling.
- A primary press and release on the same target without dragging generates a click after mouse-up. Consuming mouse-up suppresses the click.
- Capture on mouse-down or drag to keep receiving that button’s drag and release outside. Hover and bubbling continue. Only the owner can release early. Release, cancellation, window exit or unmount ends capture.
- Keys bubble from the focused widget. [TextField](#textfield) registers for native focus and requests it on click. `FocusManager` is internal. Custom widgets have no public `RequestFocus` hook.

### Examples

#### Handle a shortcut from a focused child

```csharp
public partial class SearchBox : View
{
    [State]
    private Behavior<string> Query { get; set; } = "";

    public override IEnumerable<Widget> BuildRenderTree() =>
        [
            new TextField
            {
                Value = Query,
                OnValueChange = new Action<string>(next => Query.Target = next),
            },
        ];

    public override void OnKeyDown(FlexEvent e)
    {
        if (e.KeyCode != KeyCode.F5)
            return;
        Query.Target = "";
        e.StopPropagation();
    }
}
```

#### Drag with capture and spring return

```csharp
public partial class PullHandle : View
{
    [State]
    private Behavior<Vector2> Offset { get; set; } = Spring.State(Vector2.zero);
    private Vector2 origin;

    public override IEnumerable<Widget> BuildRenderTree() =>
        [new Label { Content = "Pull", Translate = Offset }];

    public override void OnMouseDown(FlexEvent e)
    {
        if (e.Button != 0)
            return;
        origin = e.MousePosition - Offset.Value;
        e.CapturePointer();
        e.StopPropagation();
    }

    public override void OnMouseDrag(FlexEvent e)
    {
        if (e.Button != 0)
            return;
        Offset.Target = e.MousePosition - origin;
        e.StopPropagation();
    }

    public override void OnMouseUp(FlexEvent e)
    {
        if (e.Button != 0)
            return;
        Offset.Target = Vector2.zero;
        e.StopPropagation();
    }
}
```

## View

### API

```text
Tooltip                    string           null
OnClick                    Action           null
Disabled                   bool             false
BackgroundColor            Color            default(Color)
BorderColor                Color            Color.white
BackgroundImage            Texture          null
BackgroundSize             BackgroundSize   BackgroundSize.Cover
BackgroundPosition         Vector2          Vector2(0.5f, 0.5f)
BackgroundImageTintColor   Color            Color.white
BorderRadius               float            0f
BorderTopLeftRadius        float            float.NaN
BorderTopRightRadius       float            float.NaN
BorderBottomRightRadius    float            float.NaN
BorderBottomLeftRadius     float            float.NaN
BoxShadow                  Shadow           Shadow.None

Layout    FlexDirection = FlexDirections.Column, FlexShrink = 0
BackgroundSize   Cover | Contain | Stretch | OriginalSize
Shadow(Vector2 offset, float blurRadius, float spreadRadius, Color color)
```

### Semantics

- `BorderColor` needs a nonzero border width. Unset corner radii inherit `BorderRadius`. Rounding affects the painted surface only. `Shadow` spread expands the shadow footprint before blur.
- A view with `OnClick` consumes clicks even when disabled. Its `Disabled` flag does not disable child controls.

### Examples

#### Group a heading and detail

```csharp
new View
{
    PaddingAll = 8.Point(),
    Children = new WidgetList
    {
        new Label { Content = "Storage" },
        new Label { Content = "12 slots free" },
    },
}
```

#### Draw a raised surface

```csharp
new View
{
    BackgroundColor = new Color(0.12f, 0.15f, 0.18f),
    BorderRadius = 6f,
    BorderTopLeftRadius = 0f,
    BoxShadow = new Shadow(new Vector2(0f, 3f), 6f, 0f, new Color(0f, 0f, 0f, 0.4f)),
    PaddingAll = 12.Point(),
    Children = new WidgetList { new Label { Content = "Priority" } },
}
```

#### Animate a child surface on hover

```csharp
public partial class HoverCard : View
{
    [State]
    private Behavior<float> Hover { get; set; } = Spring.State(0f);

    public override IEnumerable<Widget> BuildRenderTree() =>
        [
            new View
            {
                PaddingAll = 8.Point(),
                Scale = Hover.Select(t => Vector2.one * (1f + 0.03f * t)),
                BackgroundColor = Hover.Select(t => Color.Lerp(Color.gray, Color.cyan, t)),
                Children = new WidgetList { new Label { Content = "Inspect" } },
            },
        ];

    public override void OnMouseEnter(FlexEvent e) => Hover.Target = 1f;

    public override void OnMouseLeave(FlexEvent e) => Hover.Target = 0f;
}
```

## Label

### API

```text
Content         string              null
TextTransform   TextTransformMode   TextTransformMode.None
Tooltip         string              null
AutoTooltip     bool                false
TextWrap        bool                true
TextOverflow    TextOverflowMode    TextOverflowMode.Clip
TextAlign       TextAnchor          TextAnchor.MiddleCenter
Font            GameFont            GameFont.Small
Color           Color               Color.white
AutoFit         bool                false

Layout    FlexShrink = 0f
TextTransformMode    None | Uppercase | Lowercase | Capitalize
TextOverflowMode     Clip | Ellipsis
```

### Semantics

- Constrain width to wrap. Ellipsis requires wrapping off. Explicit newlines survive. Text transformation precedes measurement.
- `AutoFit` disables wrapping, reduces font size down to `GameFont.Tiny` and then applies ellipsis. `AutoTooltip` shows elided content unless a nonempty `Tooltip` takes priority.

### Examples

#### Plain text

```csharp
new Label { Content = "Ready" }
```

#### Fit a heading

```csharp
new Label
{
    Content = "Long production queue name",
    Width = 120.Point(),
    AutoFit = true,
    AutoTooltip = true,
    TextTransform = TextTransformMode.Uppercase,
}
```

#### Wrap a description

```csharp
new Label
{
    Content = "Paused until the next shipment of steel arrives.",
    Width = 180.Point(),
    TextAlign = TextAnchor.UpperLeft,
    TextWrap = true,
}
```

#### Derive a progress caption

```csharp
public partial class ProgressCaption : View
{
    [Prop]
    public Behavior<int> Completed { get; set; }

    [Prop]
    public Behavior<int> Total { get; set; }

    public override IEnumerable<Widget> BuildRenderTree() =>
        [
            new Label
            {
                Content = Group.Combine(
                    Completed,
                    Total,
                    (done, total) => total > 0 ? $"{done}/{total}" : "Idle"
                ),
                Color = Group.Combine(
                    Completed,
                    Total,
                    (done, total) => total > 0 && done >= total ? Color.green : Color.white
                ),
            },
        ];
}
```

## Image

### API

```text
TexturePath               string            null
TextureInstance           Texture2D         null
Tooltip                   string            null
TintColor                 Color             Color.white
BorderRadius              float             0f
BorderTopLeftRadius       float             float.NaN
BorderTopRightRadius      float             float.NaN
BorderBottomRightRadius   float             float.NaN
BorderBottomLeftRadius    float             float.NaN
ResizeMode                ImageResizeMode   ImageResizeMode.ScaleToFit
UV                        Rect              Rect(0f, 0f, 1f, 1f)

Layout    FlexShrink = 0f
ImageResizeMode    ScaleToFit | ScaleAndCrop | StretchToFill
```

### Semantics

- `TextureInstance` takes precedence over `TexturePath`. Supply a texture path relative to Textures without the extension.
- `UV` uses normalized coordinates. Region dimensions affect intrinsic sizing. Corner radii clip the image itself. Compose a [View](#view) for borders or shadows.

### Examples

#### Display a supplied texture

```csharp
public static Image Icon(Texture2D texture) =>
    new Image
    {
        TextureInstance = texture,
        Width = 32.Point(),
        Height = 32.Point(),
    };
```

#### Select the right half of an atlas

```csharp
public static Image Badge(Texture2D atlas) =>
    new Image
    {
        TextureInstance = atlas,
        UV = new Rect(0.5f, 0f, 0.5f, 1f),
        ResizeMode = ImageResizeMode.ScaleAndCrop,
        Width = 48.Point(),
        Height = 48.Point(),
        BorderRadius = 8f,
    };
```

#### Pulse a notification with keyframes

```csharp
public partial class PulseIcon : View
{
    [Prop]
    public Behavior<Texture2D> Icon { get; set; }

    [State]
    private Behavior<float> Pulse { get; set; } = 0f;

    public override IEnumerable<Widget> BuildRenderTree() =>
        [
            new Image
            {
                TextureInstance = Icon,
                Width = 32.Point(),
                Height = 32.Point(),
                Scale = Pulse.Select(t => Vector2.one * (1f + t * 0.15f)),
                TintColor = Pulse.Select(t => Color.Lerp(Color.white, Color.yellow, t)),
            },
        ];

    public override void OnMouseEnter(FlexEvent e) =>
        Pulse = Animate.Keyframes<float>(
            0.4f,
            new() { Time = 0f, Value = 0f },
            new() { Time = 0.12f, Value = 1f },
            new() { Time = 0.4f, Value = 0f }
        );
}
```

## Button

### API

```text
Label                  string       null
OnClick                Action       null
Tooltip                string       null
DrawButtonBackground   bool         true
Disabled               bool         false
Font                   GameFont     GameFont.Small
TextAlign              TextAnchor   TextAnchor.MiddleCenter
Color                  Color        Color.white

Layout    FlexShrink = 0f
```

### Semantics

- The button consumes the click even when `Disabled` suppresses the action. Turn off `DrawButtonBackground` to supply a surface with [View](#view).

### Examples

#### Invoke a command

```csharp
public static Button ApplyButton(Action apply) =>
    new Button { Label = "Apply", OnClick = apply };
```

#### Compute availability from two inputs

```csharp
public partial class SaveButton : View
{
    [Prop]
    public Behavior<bool> Busy { get; set; }

    [Prop]
    public Behavior<bool> Dirty { get; set; }

    [Prop]
    public Behavior<Action> Save { get; set; }

    public override IEnumerable<Widget> BuildRenderTree() =>
        [
            new Button
            {
                Label = Busy.Select(b => b ? "Saving…" : "Save"),
                Disabled = Group.Combine(Busy, Dirty, (busy, dirty) => busy || !dirty),
                OnClick = Save,
            },
        ];
}
```

#### Delay a command with a [timeline](../flexverse-behaviors/SKILL.md#timelinebehavior)

```csharp
public partial class DelayedCommand : View
{
    [Prop]
    public Behavior<Action> Execute { get; set; }

    [State]
    private Behavior<bool> Waiting { get; set; } = false;

    [State]
    private Behavior Playback { get; set; }

    public override IEnumerable<Widget> BuildRenderTree() =>
        [
            new Button
            {
                Label = Waiting.Select(wait => wait ? "Waiting…" : "Start"),
                Disabled = Waiting,
                OnClick = new Action(Start),
            },
        ];

    private void Start() =>
        Playback = Timeline.Create(
            Timeline.Sequence(
                Timeline.Set(Refs.Waiting, true),
                Timeline.Wait(0.5f),
                Timeline.Call(() => Execute.Value?.Invoke()),
                Timeline.Set(Refs.Waiting, false)
            )
        );
}
```

## Checkbox

### API

```text
Checked         bool           false
OnValueChange   Action<bool>   null
Tooltip         string         null
Disabled        bool           false
Paintable       bool           false

Layout    Width = Widgets.CheckboxSize.Point(), Height = Widgets.CheckboxSize.Point(), FlexShrink = 0
```

### Semantics

- Only changed, enabled proposals reach `OnValueChange`. `Paintable` enables drag painting across checkboxes. Compose a [Label](#label) for visible text.

### Examples

#### Toggle a flag

```csharp
public partial class AlertToggle : View
{
    [State]
    private Behavior<bool> Alerts { get; set; } = true;

    public override IEnumerable<Widget> BuildRenderTree() =>
        [
            new Checkbox
            {
                Checked = Alerts,
                OnValueChange = new Action<bool>(next => Alerts.Target = next),
                Tooltip = "Enable alerts",
            },
        ];
}
```

#### Enable a dependent setting

```csharp
public partial class VolumeSettings : View
{
    [State]
    private Behavior<bool> Enabled { get; set; } = true;

    [State]
    private Behavior<float> Volume { get; set; } = 0.5f;

    public override IEnumerable<Widget> BuildRenderTree() =>
        [
            new Checkbox
            {
                Checked = Enabled,
                OnValueChange = new Action<bool>(next => Enabled.Target = next),
                Tooltip = "Sound",
            },
            new Label { Content = Enabled.Select(on => on ? "Volume" : "Muted") },
            new HorizontalSlider
            {
                Value = Volume,
                OnValueChange = new Action<float>(next => Volume.Target = next),
                Disabled = Enabled.Select(on => !on),
            },
        ];
}
```

#### Require permission only when enabling

```csharp
public partial class RestrictedToggle : View
{
    [Prop]
    public Behavior<bool> Allowed { get; set; }

    [State]
    private Behavior<bool> Active { get; set; } = false;

    public override IEnumerable<Widget> BuildRenderTree() =>
        [
            new Checkbox
            {
                Checked = Active,
                Disabled = Group.Combine(Allowed, Active, (allowed, active) => !allowed && !active),
                OnValueChange = new Action<bool>(next =>
                {
                    if (!next || Allowed.Value)
                        Active.Target = next;
                }),
            },
        ];
}
```

## TextField

### API

```text
Value                     string               ""
MaxLength                 int                  9999
Validator                 Func<string, bool>   null
OnValueChange             Action<string>       null
Tooltip                   string               null
Disabled                  bool                 false
Placeholder               string               null
Font                      GameFont             GameFont.Small
TextAlign                 TextAnchor           TextAnchor.MiddleLeft
Color                     Color                Color.white
DrawTextFieldBackground   bool                 true
OnSubmit                  Action               null
OnCancel                  Action               null
Multiline                 bool                 false
ReadOnly                  bool                 false

Layout    FlexShrink = 0f
```

### Semantics

- `Validator` receives the whole proposed string. Rejected edits never reach `OnValueChange`. Allow an empty string if users must clear the field.
- Enter submits. In multiline mode Enter inserts a newline and Ctrl+Enter submits. Escape invokes `OnCancel` without restoring the previous value.
- `ReadOnly` keeps native selection. Multiline read-only uses the game’s read-only style. `Disabled` suppresses editing, submit and cancel. Turn off `DrawTextFieldBackground` when a [View](#view) supplies the surface.

### Examples

#### Edit a name

```csharp
public partial class NameEditor : View
{
    [State]
    private Behavior<string> Draft { get; set; } = "";

    public override IEnumerable<Widget> BuildRenderTree() =>
        [
            new TextField
            {
                Value = Draft,
                OnValueChange = new Action<string>(next => Draft.Target = next),
                Placeholder = "Name",
                MaxLength = 40,
            },
        ];
}
```

#### Display a multiline report

```csharp
new View
{
    BackgroundColor = new Color(0f, 0f, 0f, 0.25f),
    PaddingAll = 6.Point(),
    Children = new WidgetList
    {
        new TextField
        {
            Value = "First shift\nSecond shift",
            Multiline = true,
            ReadOnly = true,
            TextAlign = TextAnchor.UpperLeft,
            Height = 96.Point(),
        },
    },
}
```

#### Validate a code and observe accepted edits

An effect runs at most once per frame. Use `OnValueChange` directly when every accepted edit must be delivered.

```csharp
public partial class CodeEditor : View
{
    [Prop]
    public Behavior<Action<string>> Changed { get; set; }

    [State]
    private Behavior<string> Draft { get; set; } = "";

    [State]
    private Behavior Notify { get; set; }

    public override void OnMount() =>
        Notify = Effect.Create(
            () => Changed.Value?.Invoke(Draft.Value),
            EffectTrigger.OnUpdate,
            Draft
        );

    public override IEnumerable<Widget> BuildRenderTree() =>
        [
            new TextField
            {
                Value = Draft,
                OnValueChange = new Action<string>(next => Draft.Target = next),
                MaxLength = 6,
                Validator = new Func<string, bool>(s => s.All(char.IsDigit)),
                OnCancel = new Action(() => Draft.Target = ""),
            },
            new Label { Content = Draft.Select(s => s.Length == 6 ? "Ready" : "Enter six digits") },
        ];
}
```

## HorizontalSlider

### API

```text
Value           float           0f
MinValue        float           0f
MaxValue        float           1f
OnValueChange   Action<float>   null
Tooltip         string          null
Disabled        bool            false
Step            float           0f

Layout    FlexShrink = 1, Width = 100.Percent()
```

### Semantics

- Positive `Step` snaps relative to `MinValue`. `MaxValue` stays reachable even if the range is not divisible by the step.
- Keep the thumb on an immediate value. Retarget a separate [spring](../flexverse-behaviors/SKILL.md#springbehavior) for a smooth preview.

### Examples

#### Adjust a fraction

```csharp
public partial class FractionEditor : View
{
    [State]
    private Behavior<float> Amount { get; set; } = 0.5f;

    public override IEnumerable<Widget> BuildRenderTree() =>
        [
            new HorizontalSlider
            {
                Value = Amount,
                OnValueChange = new Action<float>(next => Amount.Target = next),
            },
        ];
}
```

#### Show a discrete quantity

```csharp
public partial class QuantityEditor : View
{
    [State]
    private Behavior<float> Quantity { get; set; } = 5f;

    public override IEnumerable<Widget> BuildRenderTree() =>
        [
            new HorizontalSlider
            {
                Value = Quantity,
                OnValueChange = new Action<float>(next => Quantity.Target = next),
                MinValue = 5f,
                MaxValue = 100f,
                Step = 5f,
            },
            new Label { Content = Quantity.Select(n => $"{n:0} units") },
        ];
}
```

#### Smooth a fill bar independently

```csharp
public partial class LevelPreview : View
{
    [State]
    private Behavior<float> Level { get; set; } = 0f;

    [State]
    private Behavior<float> Fill { get; set; } = Spring.State(0f);

    public override IEnumerable<Widget> BuildRenderTree() =>
        [
            new HorizontalSlider
            {
                Value = Level,
                OnValueChange = new Action<float>(next =>
                {
                    Level.Target = next;
                    Fill.Target = next;
                }),
            },
            new View
            {
                Height = 6.Point(),
                Width = Fill.Select(f => (100f * Mathf.Clamp01(f)).Percent()),
                BackgroundColor = Color.cyan,
            },
        ];
}
```

## AreaSlider

### API

```text
Value           Vector2           Vector2.zero
XRange          FloatRange        FloatRange(0f, 1f)
YRange          FloatRange        FloatRange(0f, 1f)
OnValueChange   Action<Vector2>   null
Tooltip         string            null
Disabled        bool              false
Label           string            null
LabelColor      Color             Color.white

Layout    Width = 100.Point(), Height = 100.Point(), FlexGrow = 0, FlexShrink = 1
```

### Semantics

- X increases rightward and Y upward. Invert Y when projecting into downward-positive GUI coordinates. Accept the proposed `Vector2` through `OnValueChange`.

### Examples

#### Choose normalized coordinates

```csharp
public partial class PointPicker : View
{
    [State]
    private Behavior<Vector2> Point { get; set; } = Vector2.zero;

    public override IEnumerable<Widget> BuildRenderTree() =>
        [
            new AreaSlider
            {
                Value = Point,
                OnValueChange = new Action<Vector2>(next => Point.Target = next),
            },
        ];
}
```

#### Use signed axes

```csharp
public partial class DirectionPicker : View
{
    [State]
    private Behavior<Vector2> DirectionValue { get; set; } = Vector2.zero;

    public override IEnumerable<Widget> BuildRenderTree() =>
        [
            new AreaSlider
            {
                Value = DirectionValue,
                OnValueChange = new Action<Vector2>(next => DirectionValue.Target = next),
                XRange = new FloatRange(-1f, 1f),
                YRange = new FloatRange(-1f, 1f),
                Label = DirectionValue.Select(v => $"{v.x:F1}, {v.y:F1}"),
            },
        ];
}
```

#### Project the point into a marker offset

```csharp
public partial class MarkerPicker : View
{
    [State]
    private Behavior<Vector2> Point { get; set; } = new Vector2(0.5f, 0.5f);

    public override IEnumerable<Widget> BuildRenderTree() =>
        [
            new AreaSlider
            {
                Value = Point,
                OnValueChange = new Action<Vector2>(next => Point.Target = next),
            },
            new View
            {
                Width = 100.Point(),
                Height = 100.Point(),
                AlignItems = Align.Center,
                JustifyContent = Justify.Center,
                Children = new WidgetList
                {
                    new View
                    {
                        Width = 8.Point(),
                        Height = 8.Point(),
                        BackgroundColor = Color.cyan,
                        Translate = Point.Select(p => new Vector2(p.x - 0.5f, 0.5f - p.y) * 92f),
                    },
                },
            },
        ];
}
```

## ScrollView

### API

```text
Tooltip              string            null
Disabled             bool              false
ScrollHorizontal     bool              false
ScrollVertical       bool              true
OnScroll             Action<Vector2>   null
BackgroundColor      Color             default(Color)
Color                Color             default(Color)
ShowScrollbars       bool              false
SmoothScroll         bool              false
WheelStep            float             42f
AutoFadeScrollbars   bool              false

Layout    FlexDirection = FlexDirections.Column, AlignItems = Align.Stretch, FlexGrow = 1, FlexShrink = 0, FlexBasis = 0.Point(), Overflow = Overflows.Scroll
[State] ScrollPosition    Behavior<Vector2>    Vector2.zero
ScrollTo(Vector2 position), StopScrolling(), Reveal(Widget widget) → void
```

### Semantics

- Bound the parent or set `FlexBasis` and `FlexGrow` explicitly. Bars appear only on overflow with `ShowScrollbars`. `AutoFadeScrollbars` dims idle handles while tracks remain visible.
- `SmoothScroll` animates wheel input. `OnScroll` also reports animated and programmatic changes. Avoid feeding the position back into the handler.
- Call scrolling methods on the mounted instance. `Reveal` needs a measured descendant. `Disabled` blocks user scrolling.

### Examples

#### Bound a vertical list

```csharp
new ScrollView
{
    FlexGrow = 0f,
    FlexBasis = 180.Point(),
    Children = new WidgetList(
        Enumerable
            .Range(1, 40)
            .Select(i => new Label
            {
                Key = i,
                Content = $"Row {i}",
                Height = 28.Point(),
            })
    ),
}
```

#### Scroll a horizontal strip

```csharp
new ScrollView
{
    FlexDirection = FlexDirections.Row,
    ScrollVertical = false,
    ScrollHorizontal = true,
    ShowScrollbars = true,
    Children = new WidgetList(
        Enumerable
            .Range(1, 12)
            .Select(i => new Label
            {
                Key = i,
                Content = $"Card {i}",
                Width = 100.Point(),
            })
    ),
}
```

#### Report animated motion outside the viewport

```csharp
public partial class ScrollReport : View
{
    [State]
    private Behavior<float> Distance { get; set; } = 0f;

    public override IEnumerable<Widget> BuildRenderTree() =>
        [
            new Label { Content = Distance.Select(y => $"Offset: {y:0}") },
            new ScrollView
            {
                SmoothScroll = true,
                ShowScrollbars = true,
                AutoFadeScrollbars = true,
                WheelStep = 56f,
                OnScroll = new Action<Vector2>(p => Distance.Target = p.y),
                Children = new WidgetList(
                    Enumerable
                        .Range(1, 40)
                        .Select(i => new Label
                        {
                            Key = i,
                            Content = $"Row {i}",
                            Height = 28.Point(),
                        })
                ),
            },
        ];
}
```

#### Return to the top from a nested control

```csharp
public partial class LogList : ScrollView
{
    public override IEnumerable<Widget> BuildRenderTree()
    {
        foreach (var row in base.BuildRenderTree())
            yield return row;
        yield return new Button
        {
            Label = "Back to top",
            OnClick = new Action(() => ScrollTo(Vector2.zero)),
        };
    }
}
```

## CanvasView

### API

```text
Pan          Vector2   Vector2.zero
Zoom         float     1f
MinZoom      float     0.1f
MaxZoom      float     8f
SmoothZoom   bool      false

Layout    FlexDirection = FlexDirections.Column, FlexShrink = 0f, Overflow = Overflows.Hidden
```

### Semantics

- Bound the viewport. Pan and zoom transform only the child coordinate space. Effective zoom is positive and clamped.
- Drag with the middle button or left-drag empty canvas. Wheel zoom anchors at the pointer. A nested [ScrollView](#scrollview) takes precedence.
- `SmoothZoom` animates both `Pan` and `Zoom`. Gestures can replace the behaviors. Use `Watch` to follow replacements.

### Examples

#### Create a bounded canvas

```csharp
new CanvasView
{
    Width = 320.Point(),
    Height = 180.Point(),
    Children = new WidgetList
    {
        new Label { Content = "Origin", Width = 80.Point() },
    },
}
```

#### Explore an image with smooth wheel zoom

```csharp
public static CanvasView Map(Texture2D texture) =>
    new CanvasView
    {
        Height = 320.Point(),
        MinZoom = 0.5f,
        MaxZoom = 4f,
        SmoothZoom = true,
        Children = new WidgetList
        {
            new Image
            {
                TextureInstance = texture,
                Width = 512.Point(),
                Height = 512.Point(),
            },
        },
    };
```

#### Animate a reset on a secondary press

```csharp
public partial class MapCanvas : CanvasView
{
    public override void OnMouseDown(FlexEvent e)
    {
        if (e.Button != 1)
        {
            base.OnMouseDown(e);
            return;
        }
        Pan = Animate.FromTo(Pan.Value, Vector2.zero, 0.2f, Easing.CubicEaseOut);
        Zoom = Animate.FromTo(Zoom.Value, 1f, 0.2f, Easing.CubicEaseOut);
        e.StopPropagation();
    }
}
```

## FVUI

### API

```text
FVUI.Render(string key, Rect rect, Widget root) → IReadOnlyDictionary<Widget, Rect>
FVUI.GetEngine(string key) → WidgetEngine
FVUI.Release(string key) → bool
```

### Semantics

- Use one stable key per concurrent host. `Render` processes input, reconciles the root, consumes queued changes, updates dirty layout and draws. Returned rectangles are keyed by mounted instances.
- Pass `rect` in the current IMGUI coordinate space. Inside a group use group-relative coordinates. Inside a native scroll view use content coordinates. Keep the host’s begin/end calls paired around `Render`.
- `GetEngine` returns null for an unknown key. `Release` unmounts the tree and returns whether the key existed. Call it when the host closes.

### Examples

#### Host a label

```csharp
public class StatusHost
{
    private readonly string key = Guid.NewGuid().ToString("N");

    public void Draw(Rect rect, string status) =>
        FVUI.Render(key, rect, new Label { Content = status });

    public void Close() => FVUI.Release(key);
}
```

#### Own a model for the lifetime of a panel

The model owns its reactive properties. The panel initializes the model once and calls `ReleaseFvp()` on unmount. The host below supplies the accent color and the steps.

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

```csharp
public partial class BatchPanel : View
{
    [Prop]
    public Behavior<Action[]> Steps { get; set; } = Array.Empty<Action>();

    [Context]
    public Behavior<Color> Accent { get; set; }
    private readonly BatchFlow flow = new();

    public override void OnMount() => flow.Initialize();

    public override void OnUnmount() => flow.ReleaseFvp();

    public override IEnumerable<Widget> BuildRenderTree() =>
        [
            new Label { Content = flow.Progress.Select(p => $"Processed {p:P0}"), Color = Accent },
            new Button
            {
                Label = "Run",
                Disabled = flow.Running,
                OnClick = new Action(() => flow.Run(Steps.Value)),
            },
            new Button
            {
                Label = "Stop",
                Disabled = flow.Running.Select(running => !running),
                OnClick = new Action(flow.Stop),
            },
        ];
}
```

#### Supply an accent to BatchPanel

```csharp
public partial class ThemeScope : View
{
    [Context]
    public Behavior<Color> Accent { get; set; } = Color.cyan;
}

public class BatchHost
{
    private readonly string key = Guid.NewGuid().ToString("N");

    public void Draw(Rect rect, Action[] steps) =>
        FVUI.Render(
            key,
            rect,
            new ThemeScope { Children = new WidgetList { new BatchPanel { Steps = steps } } }
        );

    public void Close() => FVUI.Release(key);
}
```
