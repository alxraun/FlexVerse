---
name: flexverse-pytest
description: Write, run and diagnose live FlexVerse CSX scenarios through pytest and RimWorldHarness.
---

## Live tests

```text
uv run Scripts/test.py [--no-window] [-m <markers>] [-k <expression>] [path]
```

- The default suite excludes `widgets`, `performance`, `soak` and `distribution`. Use `-m` to override it, even when supplying a path.
- Write one scenario per `Tests/<topic>/**/test_*.csx`. The runner reuses the game, so release resources in `finally`.
- Use relative `#load` paths for `Tests/fixtures/` and `Tests/lib/assert.csx`.
- List compatibility mods under `with` in `Tests/compatibility/<packageId>/mods.yaml`.

## Widgets

```bash
uv run Scripts/test.py -m "widgets and not performance"
```

- Build trees in `Tests/widgets/<widget>/` directly in CSX. Use compiled probes only for generated or woven code.
- Load `Tests/fixtures/widget_window.csx`. Mount with `WidgetWindow.Open` and find mounted widgets by key with `WidgetHost.Instance<T>`.
- Assert behavior in code, capture key states with `Shot` and call `Close` in `finally`.

## Performance

```bash
uv run Scripts/test.py --no-window -m performance
uv run Scripts/compare.py BEFORE AFTER
```

## Diagnostics

- In the reported run directory, check `pytest/pytest.log` for assertions, `logs/Player.log` for game exceptions and `logs/rwh.log` for launch failures.
- Inspect `screenshots/` for visual failures and `pytest/performance/` for benchmark results.
