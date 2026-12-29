---
name: flexverse-pytest
description: Write, run and diagnose live FlexVerse CSX scenarios through pytest and RimWorldHarness.
---

## Live tests

```text
uv run Scripts/test.py [--no-window] [-m <marker-expression>] [-k <name-expression>] [path] [pytest-options]
```

- For functional scenarios the runner passes `-FlexVerseLog` automatically and leaves Explorer closed.
- The default run excludes `widgets` and `performance`. Override it with `-m widgets` or `-m performance`. Use `-k` or a path to narrow the selection.
- Each `Tests/<topic>/**/test_*.csx` file is one scenario. The runner reuses the game across scenarios with the same mod list and launch configuration. Release resources in `finally`.
- Load shared fixtures from `Tests/fixtures/` and assertions from `Tests/lib/assert.csx` using relative `#load` paths.
- For compatibility scenarios, list additional mod IDs under `with` in `Tests/compatibility/<packageId>/mods.yaml`.

## Widgets

- Put scenarios in `Tests/widgets/<widget>/` under the shared `widgets` marker.
- Build the tree directly in CSX. Reserve compiled probes for cases requiring generated or woven code.
- Load `Tests/fixtures/widget_window.csx`. Use `WidgetWindow.Open` to mount the tree and `WidgetHost.Instance<T>` to access mounted widgets by key.
- Assert behavior in code and capture each key visual state with `Shot`. Call `Close` in `finally`.

```csharp
static Task<WidgetHost> WidgetWindow.Open(string widget, string scenario, Widget root, float width = 420f, float height = 260f)
```

### WidgetHost

```csharp
T Instance<T>(string key) where T : Widget
Rect LayoutRect(Widget widget)
Task WaitRepaints(int count = 1)
Task Click(string key, float u = 0.5f, float v = 0.5f, MouseButton button = MouseButton.Left)
Task Drag(string key, Vector2 from, Vector2 to, MouseButton button = MouseButton.Left)
Task Scroll(string key, float u, float v, int steps)
Task Type(string text)
Task Press(params KeyCode[] keys)
Task<string> Shot(string state)
void Close()
```

## Performance

```bash
uv run Scripts/test.py --no-window -m performance
```

- Benchmarks run separately in Release with logging and Explorer disabled. Use `-k` to select workloads.
- Load `Tests/fixtures/benchmark.csx` in `Tests/performance/`. Validate equivalent vanilla and FlexVerse states before timing comparisons.
- Read `pytest/performance/` in the reported Run. Compare UI pass costs and whole-frame timing separately.

## Diagnostics

- Use the run directory reported by pytest. Check `pytest/pytest.log` for assertions, `logs/Player.log` for game exceptions, `logs/rwh.log` for launch failures and `screenshots/` for visual evidence.
