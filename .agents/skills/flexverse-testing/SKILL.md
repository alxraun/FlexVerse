---
name: flexverse-testing
description: Run FlexVerse tests — xunit offline and the live pytest suite via RimWorldHarness — write C# scenarios and fixtures, and read run evidence.
---

## Rules

- Two suites, run separately: offline xunit is plain `dotnet test`; the live suite is `uv run Scripts/test.py` (pass `--no-window` unless a visible window is wanted). Never adopt or stop a user's rwh Run; the runner owns its own.
- Put facts provable without the game in xunit (`Source/FlexVerse.Test/Xunit`, one directory per tested project). A live scenario must need the real Unity/Verse session: the frame loop, text measurement, windows and input, or other mods.
- One scenario per `Tests/<topic>/test_*.csx`, run serially at the main menu on the game thread. Close the windows, release engines (`FVUI.Release`) and unsubscribe behaviors you created — the next file reuses the same game.
- Probe widgets that need generated or woven code are compiled in `Source/FlexVerse.Test/Explorer/Probes/` (namespace `FlexVerse.Test.Explorer.Probes`); scenarios reference them and every active mod assembly directly, never through reflection.
- Compatibility: `Tests/compatibility/<packageId>/mods.yaml` lists extra package IDs after the test profile; the runner restarts the game when the mod list changes. Prove compatibility with explicit scenarios, not by diffing runs.
- Directory names under `Tests/` are pytest markers (`pytest.ini`): `-m focus`, `-m "not compatibility"`.
- Verdicts come from pytest outcomes only; `[FV][M-` markers in `Player.log` are evidence for humans.
- Game, mods, profiles and the build-before-launch hook live in `rwh.yaml`; never add staging or launch logic to `Scripts/`.
- Run harnesses only when the change is significant enough to verify; read failures per Evidence.

## Reference

```bash
dotnet test -c Release                           # offline xunit suite
dotnet test --filter WidgetEngineTests           # narrow by test name
uv run Scripts/test.py                           # whole live suite
uv run Scripts/test.py -m focus                  # marker from the directory name
uv run Scripts/test.py Tests/label/test_constraints.csx
uv run Scripts/test.py --no-window -k submit -vv
rwh run                                          # manual session, default profile + Explorer
rwh run -- -NoWindow
rwh status --json                                # active or last Run
```

```text
Source/FlexVerse.Test/Xunit/            offline suite (dotnet test, Release)
Tests/<topic>/test_*.csx                live suite, profile test
Tests/compatibility/<packageId>/test_*.csx   test profile + --with from mods.yaml
Tests/fixtures/*.csx                    shared helpers (probe_window, focus, flexevent)
Tests/lib/assert.csx                    assertions
Source/FlexVerse.Test/Explorer/         Explorer mod + Probes/ (compiled probes)
Mods/{FlexVerse,FlexTools,FlexVerse.Test}   deployed by dotnet build, addressed by rwh.yaml
.rwh/runs/<NNNN>/logs/Player.log        game log of the Run
.rwh/runs/<NNNN>/logs/rwh.log           hooks, launch, runtime
.rwh/runs/<NNNN>/pytest/pytest.log      every rwh command, item outcome, assertion text
```

```yaml
# rwh.yaml — the single description of the external world
mods:
  brrainz.harmony: { workshop: 2009463077 }
  flexverse.framework: { path: Mods/FlexVerse, exclude: [bin/, obj/] }
  flexverse.tools: { path: Mods/FlexTools, exclude: [bin/, obj/] }
  flexverse.test: { path: Mods/FlexVerse.Test, exclude: [bin/, obj/] }
hooks: { beforeRun: [dotnet build ...] }
profiles: { test: [brrainz.harmony, flexverse.framework, flexverse.test], default: [..., flexverse.tools] }

# Tests/compatibility/flexverse.tools/mods.yaml
with:
  - flexverse.tools
```

```csharp
#load "../lib/assert.csx"
#load "../fixtures/probe_window.csx"
#load "../fixtures/focus.csx"
#load "../fixtures/flexevent.csx"
// Implicit usings: System, System.Linq, System.Threading.Tasks, Verse, RimWorld, UnityEngine, RwhRuntime.
// Fresh compilation per exec; only the live game persists between files.

await Rwh.WaitFrames(2);                       // subsequent game updates, even paused
await Rwh.WaitTicks(30);                       // simulation ticks
await Rwh.Keyboard.Press(KeyCode.F12);         // real input: Down/Up, Type, Mouse.Click/Drag/Scroll
Console.WriteLine(await Rwh.Screen.Screenshot()); // project-relative PNG path under the Run

await ProbeWindow.Run(rect => { /* runs once on Repaint; an exception fails the scenario */ });
await Focus.Open();                            // opens the probe window, removes startup dialogs
await Focus.Click();                           // programmatic mouse down on the TextField
await Focus.Press(KeyCode.Return);             // synthetic key through FVUI
Focus.Seen("key:submit"); Focus.NotSeen("key:cancel"); Focus.StillOpen(); Focus.Close();

var tree = Events.Tree(new ProbeParent(), new ProbeChild(), new ProbeGrandchild());
Events.MouseDown(tree, Events.Grandchild(tree));   // bubbles like the engine
Events.Enter(tree, tree.GetRootInstance()); Events.Leave(tree, tree.GetRootInstance());
Events.Seen("click:parent"); Events.NotSeen("stop:child");

Assert.True(ok); Assert.False(ok);
Assert.Equal(expected, actual); Assert.Null(value); Assert.NotNull(value);
Assert.Empty(items); Assert.Contains(item, items);   // optional trailing message
// Failure: "<file>:<line> <message>\nExpression: …\nExpected: …\nActual: …" => SCRIPT_ERROR
```

```csharp
// Source/FlexVerse.Test/Explorer/Probes — compiled with the generators, no [Screen]
EventProbe.Clear() | Record(fact) | Seen(fact)       // facts: click:*, stop:*, hover:enter|leave
ProbeParent/ProbeChild/ProbeGrandchild, StopParent/StopChild/StopGrandchild, HoverProbe : Widget
FocusProbe facts: gui:frame, click:emulated, key:injected:<key>, key:submit, key:cancel
FocusProbeWindow : Window   // FVUI key "focus-probe"; FocusProbeWindow.ReleaseEngine()
InspectorProbeRoot : Widget // Speed(Prop) Counter, ShowChild(State) Baseline(FVP) InheritedSpeed(Prop, virtual) Unannotated
LabelMeasurementProbe : Label // Measure(width, MeasureMode, height, MeasureMode) => Size
```

```text
Explorer: rwh run — the Explorer window opens by itself at the main menu
          (F12 toggles the FlexTools inspector when flexverse.tools is loaded).
Exit codes: 0 pass · 1 failures · 2 harness did not run (build hook failed, rwh error, no tests collected)
```

## Evidence

- Start with the pytest summary, then `.rwh/runs/<NNNN>/pytest/pytest.log` (every rwh command with its JSON result, item outcomes, assertion text), then `logs/Player.log` for game exceptions and `[FV][M-` events.
- `Player.log` of the numbered Run is the primary source; `pytest.log` is the transcript. Silence is never green: a scenario that did not run is not a pass.
- xunit green + live red points at runtime integration (Unity/Verse behavior), not module logic.
- `rwh status --json` tells which Run is live and whether the game is `ready`; a failed `beforeRun` hook surfaces as `HOOK_FAILED` in pytest.log and exit 2.
