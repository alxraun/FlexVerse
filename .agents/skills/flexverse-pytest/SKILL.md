---
name: flexverse-pytest
description: Write and run live FlexVerse C# scenarios and fixtures with pytest and RimWorldHarness, maintain Scripts/test.py, and diagnose Run failures.
---

## Live suite

- Use a live Run for Unity frames, text measurement, input, windows or mod integration. Use flexverse-xunit for offline logic.
- Let the runner own its Run. Never adopt or stop a user's Run.
- Keep staging, profiles and build hooks in rwh.yaml. Use --no-window unless a visible window is requested.
- Select directory markers with -m and test names with -k.

```bash
uv run Scripts/test.py --no-window
uv run Scripts/test.py --no-window -m focus
uv run Scripts/test.py --no-window -m "not compatibility"
uv run Scripts/test.py --no-window -k submit -vv
uv run Scripts/test.py --no-window Tests/label/test_constraints.csx
```

## Scenarios

- Write one scenario per Tests/<topic>/test_*.csx. Scripts compile separately and run serially on the game thread at the main menu.
- Clean up in finally. Close windows, call FVUI.Release and unsubscribe behaviors. The game persists between files.
- Reference active mod assemblies directly. For generated or woven widgets, see flexverse-explorer and import FlexVerse.Test.Explorer.Probes.
- Assert compatibility explicitly in Tests/compatibility/<packageId>/test_*.csx. The runner restarts when the mod list changes.

```yaml
# Tests/compatibility/flexverse.tools/mods.yaml — append to the test profile
with:
  - flexverse.tools
```

## Fixture API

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


## Evidence

- Start with the pytest summary. Only pytest outcomes determine pass or fail. Missing scenarios and silent logs prove nothing.
- Check the numbered Run for assertion details, game exceptions and [FV][ events.

```bash
rwh status --json  # active or last Run, readiness
```

```text
Scripts/test.py    0 pass | 1 failures | 2 harness error or no tests collected
.rwh/runs/<NNNN>/
  pytest/pytest.log    rwh JSON, outcomes, assertions, HOOK_FAILED (beforeRun)
  logs/Player.log      game exceptions and events
  logs/rwh.log         hooks, launch, runtime
```
