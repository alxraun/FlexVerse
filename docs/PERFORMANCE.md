# FlexVerse performance

- Run commands from the repository root.
- Use a host display and hardware GPU even with `--no-window`.
- Run Release builds with Explorer, FlexVerseLog and profilers disabled.

## Run benchmarks

- Preview the selection offline, then run a single scenario in RimWorld.

```bash
uv run Scripts/test.py --collect-only -q -m performance
uv run Scripts/test.py --no-window -m performance -k static_trees
```

- Run the full suite, including widget benchmarks.

```bash
uv run Scripts/test.py --no-window -m performance
```

- Check memory retention separately after lifecycle changes.

```bash
uv run Scripts/test.py --no-window -m soak
```

## Read a report

- Open `pytest/performance/summary.txt` under the run directory printed by pytest.
- Check the revision and settings in `metadata.json` and the selected GPU in `logs/Player.log`.
- Check each variant's `scope` in `results.csv`. The fixture warms up for 120 frames and measures 600 frames at a target of 144 FPS.
- Use `frame_pass_ms_*` for UI time and `frame_pass_alloc_*` for managed bytes allocated on the measured thread. Each frame's measured passes are summed before computing percentiles.
- Use `frames.csv` to check spikes and GC activity. The full frame interval (`frame_ms`) can stay near 6.94 ms at 144 FPS even when UI time changes.
- Inspect `events.csv` and `samples.csv` for individual IMGUI passes and layout work.
- Check both variants in `paired.csv`. Some pairs compare two FlexVerse modes. Controls are reported separately and never subtracted.

## Compare revisions

- Use clean checkouts, identical scenarios and the same game, hardware and display settings.
- Verify that both revisions produce equivalent geometry, screenshots and model state.
- For a quick comparison, pass two local run numbers in before/after order.

```bash
uv run Scripts/compare.py 0001 0002
```

- For a baseline, alternate three independent runs per revision, one game at a time.
- Archive each run before RimWorldHarness rotates it out. Set `run` to the actual run directory and use a fresh session name on each side.
- Keep logs and screenshots outside the report directories.

```bash
run=.rwh/runs/0001
exp=.work/performance/experiment-01
side=before
session=run1
mkdir -p "$exp/$side" "$exp/evidence/$side/$session"
cp -r "$run/pytest/performance" "$exp/$side/$session"
cp -r "$run/logs" "$run/screenshots" "$run/pytest/pytest.log" "$exp/evidence/$side/$session/"
```

- Repeat for `after`, then compare the two sets offline.

```bash
uv run Scripts/compare.py "$exp/before" "$exp/after"
```

- Review `invalid` and `notes`. Exit code 2 indicates a comparison error. A valid comparison can still show a regression.
- Read each delta as the mean across after sessions minus the mean across before sessions.
- Treat a single run on either side as preliminary. With repeats, `differs` means the absolute delta exceeds the larger of the two within-group ranges.
- Check absolute changes, P95 and P99 across runs. Profile suspected causes in a separate run and repeat the benchmark without tracing.
