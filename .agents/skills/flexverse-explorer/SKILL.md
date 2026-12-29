---
name: flexverse-explorer
description: Run the interactive FlexVerse Explorer, edit its scenarios and showcases, or build compiled probes for live tests.
---

## Explorer

- Launch the default profile from the repo root. Explorer opens at the main menu.

```bash
rwh status --json
rwh run
```

```text
Source/FlexVerse.Test/Explorer/
  ExplorerMod.cs    settings, logging, Harmony patches
  Scenarios/        interactive examples
  Showcases/        standalone demos
  Probes/           compiled widgets for Tests/**/*.csx
.rwh/runs/<NNNN>/logs/
  rwh.log           hooks and launch
  Player.log        game exceptions
```

## Probe API

- Put widgets requiring generators or weaving in Probes/ without [Screen].
- Use flexverse-pytest for the calling scripts and fixtures.

```text
namespace FlexVerse.Test.Explorer.Probes
EventProbe.Clear() | Record(fact) | Seen(fact)       // facts: click:*, stop:*, hover:enter|leave
ProbeParent/ProbeChild/ProbeGrandchild, StopParent/StopChild/StopGrandchild, HoverProbe : Widget
FocusProbe facts: gui:frame, click:emulated, key:injected:<key>, key:submit, key:cancel
FocusProbeWindow : Window   // FVUI key "focus-probe"; FocusProbeWindow.ReleaseEngine()
InspectorProbeRoot : Widget // Speed(Prop) Counter, ShowChild(State) Baseline(FVP) InheritedSpeed(Prop, virtual) Unannotated
LabelMeasurementProbe : Label // Measure(width, MeasureMode, height, MeasureMode) => Size

```
