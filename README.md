# FlexVerse

A modular framework for RimWorld mod development.

- [Behaviors](#meet-behaviors) — reactive state, computed values, animations and timelines.
- [Widgets](#meet-widgets) — declarative UI with flexbox layout, built on Unity IMGUI.
- [LM](#meet-lm) — planned.

https://github.com/user-attachments/assets/875337dc-7f9b-4d13-97ab-5cd83ef504ef

> [!WARNING]
> FlexVerse is a working prototype. The API may change without backward compatibility.

## Meet Behaviors

When you assign a property in FlexVerse, you can say **“Here’s how X behaves.”**
Take a vehicle’s speed. It can hold steady, ease to a stop, or follow the throttle.
All three fit the same `Behavior<float>` property.

```csharp
Speed = 10f;                              // Hold at 10.
Speed = Animate.To(0f, 2f);               // Slow to a stop over two seconds.
Speed = Throttle.Select(t => t * 10f);    // Follow the throttle as it changes.
```

Each assignment replaces the previous behavior. Code that reads `Speed.Value`
stays the same. It always gets the current speed, even midway through a transition.

Behaviors work independently of the UI. Widgets use them for everything from
the text of a label to the opacity of a panel.

## Meet Widgets

### Building a widget tree

A `View` arranges its children with flexbox. This counter stacks a label above
a button. The panel owns the count, and the label derives its text from it.

```csharp
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

internal partial class CounterPanel : View
{
    [State] private Behavior<int> Count { get; set; } = 0;

    public override IEnumerable<Widget> BuildRenderTree() =>
    [
        new Label
        {
            Content = Count.Select(n => $"Clicks: {n}"),
            Height = 30.Point(),
        },
        new Button
        {
            Label = "+1",
            Height = 30.Point(),
            OnClick = new Action(() => Count.Target++),
        },
    ];
}
```

Clicking the button changes `Count.Target`. The label’s text updates automatically.

### Creating a custom widget

FlexVerse handles layout and passes the resulting rectangle to `OnGUI`.
You can draw inside it with familiar RimWorld IMGUI calls.

```csharp
internal partial class CounterLabel : Widget
{
    [Prop] public Behavior<int> Count { get; set; } = 0;

    public override void OnGUI(Rect rect)
    {
        Widgets.Label(rect, $"Clicks: {Count.Value}");
    }
}
```

Replace the `Label` in `CounterPanel` with this child. The panel still owns
the count, and the custom widget now handles formatting.

```csharp
new CounterLabel { Count = Count, Height = 30.Point() },
```

### Rendering in a RimWorld window

Keep one root widget and a stable key for the lifetime of the window.
Pass both to `FVUI.Render` on each IMGUI pass and release the tree when the window closes.

```csharp
internal class CounterWindow : Window
{
    private readonly string key = Guid.NewGuid().ToString();
    private readonly CounterPanel panel = new();

    public override void DoWindowContents(Rect inRect)
    {
        FVUI.Render(key, inRect, panel);
    }

    public override void PostClose()
    {
        base.PostClose();
        FVUI.Release(key);
    }
}
```

## Meet LM

Language model support is planned.

## Explore

| Resource | What you’ll find |
| --- | --- |
| [Behaviors](Skills/flexverse-behaviors/SKILL.md) | Reactive models, computed values, springs and timelines |
| [Widgets](Skills/flexverse-widgets/SKILL.md) | Controls, layout, drawing and input handling |
| [RimRewind](Source/FlexVerse.Test/Explorer/Showcases/RimRewind/) | A settings screen with popup menus and animated controls |

## Installation

Target RimWorld 1.7 and .NET 10. Add a direct package reference alongside your
game references. The package includes the source generator and property weaver.

```xml
<ItemGroup>
  <PackageReference Include="FlexVerse" Version="[0.1.0-alpha.1]" />
</ItemGroup>
```

### Shared (default)

NuGet provides a compile-only reference assembly.
The Workshop mod provides the executable DLL. Declare a dependency on `alx.flexverse` in About.xml
and load it before your mod. The player needs the separate FlexVerse mod.

### Embedded

For a standalone mod, set `<FlexVerseEmbedded>true</FlexVerseEmbedded>` in
a project property group. Ship the versioned runtime DLL from the build
output alongside your mod assembly.

## Development

Requires the .NET 10 SDK.

```bash
dotnet build
dotnet test
```

## License

FlexVerse is released under the [MIT license](LICENSE). Third-party components and their licenses are listed in [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
