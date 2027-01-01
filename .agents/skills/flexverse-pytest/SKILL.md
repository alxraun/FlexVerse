---
name: flexverse-pytest
description: Write, run and diagnose live FlexVerse CSX scenarios through pytest and RimWorldHarness.
---

## Live tests

```text
uv run Scripts/test.py [--no-window] [-m <marker-expression>] [-k <name-expression>] [path] [pytest-options]
```

- For functional scenarios the runner passes `-FlexVerseLog` automatically and leaves Explorer closed.
- The default run excludes `widgets`, `performance`, `soak` and `distribution`. Override with the relevant marker (`-m widgets`, `-m performance`, `-m soak`). Use `-k` or a path to narrow the selection.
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
uv run Scripts/compare.py BEFORE AFTER
```

- Opt-in soak retention check: `uv run Scripts/test.py --no-window -m soak` (`Tests/soak/test_memory_retention.csx`; 5×400 open/change/close cycles with real repaint rendering, GC/memory between series, WeakReference and subscription checks; excluded by default; no arbitrary memory thresholds; observed run: 2000 cycles, 0 surviving weak witnesses, managed heap did not grow after full GC).
- Benchmarks run separately in Release with logging and Explorer disabled on the host display/GPU (check `Selected GPU` in `logs/Player.log`); do not use Xvfb or software Vulkan. Nested directories combine markers: `widgets and performance` selects widget benchmarks, `widgets and not performance` widget functional checks, `performance and not widgets` general workloads.
- Load `Tests/fixtures/benchmark.csx` in `Tests/performance/` and `Tests/widgets/<widget>/performance/`. Validate equivalent vanilla and FlexVerse states, screenshots and geometry before timing; use `WheelStep = 40` for equivalent ScrollView vs Waylith vanilla and record default behavior separately.
- Fixture pins 144 fps target (`Application.targetFrameRate` and `EngineWindow.TargetFrameRateOverride`) and captures IMGUI event names from `Event.current.type.ToString()` outside the timer.
- Clean baselines require a dedicated local git snapshot with `dirty=false` metadata; `Scripts/compare.py` rejects mixed conditions/incomplete data. Read `pytest/performance/` in the reported Run: `samples.csv`, `frames.csv`, `events.csv`, `results.csv` (`frame_pass_*` UI per frame), `paired.csv`, `summary.txt`, `metadata.json`. `Scripts/compare.py` compares Runs, report directories or session series offline and exits 2 on invalid conditions/data without stability verdicts.
- Control cases in `test_measurement_boundaries.csx` measure empty area/window/root/single Label boundaries; never subtract them automatically. Keep pass UI cost and whole-frame/GC timing separate.
- `dotnet-trace` attaches with `TMPDIR=/proc/<pid>/root/tmp`; `topN` shows CPU stacks; allocation types/stacks can be analyzed with `Microsoft.Diagnostics.Tracing.TraceEvent.dll` (`GCAllocationTickTraceData`, `CallStack()`), sampled and without exact warmup filtering unless markers exist.

## Diagnostics

- Use the run directory reported by pytest. Check `pytest/pytest.log` for assertions, `logs/Player.log` for game exceptions, `logs/rwh.log` for launch failures and `screenshots/` for visual evidence.
