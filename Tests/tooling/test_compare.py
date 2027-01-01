# parents: @.frostline/graph/m-pytest-performance.xml
"""Offline checks of Scripts/compare.py on synthetic reports."""
import csv
import importlib.util
import json
from pathlib import Path

import pytest

ROOT = Path(__file__).resolve().parents[2]
SPEC = importlib.util.spec_from_file_location("compare", ROOT / "Scripts" / "compare.py")
compare_module = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(compare_module)

FIELDS = [
    "scenario", "case_id", "workload", "kind", "phase", "variant", "size", "scope",
    "warmup", "frames", "passes", "pass_ms_mean", "pass_alloc_mean",
    "frame_pass_ms_mean", "frame_pass_ms_p95", "frame_pass_ms_p99",
    "frame_pass_alloc_mean", "frame_pass_alloc_p95", "frame_pass_alloc_p99",
    "frame_ms_mean", "gc_total",
]
BASE = {
    "pass_ms_mean": 0.100, "pass_alloc_mean": 1000, "frame_pass_ms_mean": 0.2,
    "frame_pass_ms_p95": 0.3, "frame_pass_ms_p99": 0.4, "frame_pass_alloc_mean": 2000,
    "frame_pass_alloc_p95": 2200, "frame_ms_mean": 1.0, "gc_total": 5,
}
# Names and sample values as saved by benchmark.csx into metadata.json (Run 0242).
ENV = {
    "rimworld_version": "1.7.5041.1065", "unity_version": "Waylith",
    "runtime": ".NET 10.0.15-waylithclr.dev", "os": "Linux 7.3.11", "processor_count": "16",
    "mods": "brrainz.harmony,ludeon.rimworld,rwh.runtime,alx.flexverse,flexverse.test",
    "resolution": "1280x1080", "prefs_screen_size": "1280x1080", "ui_scale": "1",
    "monitor_refresh_rate_hz": "143.88173525506338", "screen_refresh_rate_hz": "144",
    "application_target_frame_rate": "144", "frame_rate_cap": "144 fps from monitor refresh",
    "vsync_count": "1", "build.flexverse": "Release", "build.explorer": "Release",
    "flexverse_log_enabled": "False", "explorer_open": "False",
    "command_line": "/game/RimWorld/RimWorld.dll -savedatafolder=../AppData -NoWindow",
    "run": "0001", "flexverse_assembly": "/game/RimWorld/Mods/alx.flexverse/Assemblies/FlexVerse.dll",
}


def write_session(path, cases, commit="c0" * 20, dirty=False, diff="d" * 64,
                  frames=600, env=None, write_results=True):
    """Write a minimal report directory: results.csv + metadata.json."""
    path.mkdir(parents=True)
    if not write_results:
        return
    with (path / "results.csv").open("w", newline="", encoding="utf-8") as stream:
        writer = csv.DictWriter(stream, fieldnames=FIELDS)
        writer.writeheader()
        for case_id, values in cases.items():
            writer.writerow({
                "scenario": "performance/test_x.csx", "case_id": case_id,
                "workload": "x", "kind": "comparison", "phase": "active",
                "variant": "flexverse", "size": "10", "scope": "ui",
                "warmup": 120, "frames": frames, "passes": 1200,
                **{key: str(value) for key, value in {**BASE, **values}.items()},
            })
    metadata = {"git": {"commit": commit, "dirty": dirty, "diff_sha256": diff},
                "environment": {**ENV, "run": path.name, **(env or {})}}
    (path / "metadata.json").write_text(json.dumps(metadata), encoding="utf-8")


def load(side):
    return [compare_module.load_session(name, path) for name, path in compare_module.resolve_sessions(side)]


def rows_of(result, case_id):
    return {row["metric"]: row for row in result["rows"] if row["case_id"] == case_id}


def test_repeated_sessions_same_revision_are_within_spread(tmp_path):
    for name, value in (("s1", 0.100), ("s2", 0.104), ("s3", 0.096)):
        write_session(tmp_path / "before" / name, {"x:1:active": {"pass_ms_mean": value}})
    for name, value in (("s1", 0.103), ("s2", 0.099), ("s3", 0.101)):
        write_session(tmp_path / "after" / name, {"x:1:active": {"pass_ms_mean": value}})

    result = compare_module.compare(load(tmp_path / "before"), load(tmp_path / "after"))

    assert result["invalid"] == []
    assert rows_of(result, "x:1:active")["pass ms"]["verdict"] == "within spread"
    assert "revision: c0c0c0c0c0c0 [3 session(s)]" in result["notes"][0]
    assert result["notes"][0].startswith("before") and result["notes"][1].startswith("after")


def test_series_detects_real_change(tmp_path):
    write_session(tmp_path / "before" / "s1", {"x:1:active": BASE})
    write_session(tmp_path / "before" / "s2", {"x:1:active": BASE})
    write_session(tmp_path / "after" / "s1", {"x:1:active": {"pass_ms_mean": 0.5}})
    write_session(tmp_path / "after" / "s2", {"x:1:active": {"pass_ms_mean": 0.7}})

    result = compare_module.compare(load(tmp_path / "before"), load(tmp_path / "after"))
    rows = rows_of(result, "x:1:active")

    assert result["invalid"] == []
    assert rows["pass ms"]["verdict"] == "differs" and rows["pass ms"]["pct"] == pytest.approx(500)
    assert rows["pass B"]["verdict"] == "within spread" and rows["pass B"]["spread"] == 0
    assert set(rows) == {title for _, title in compare_module.METRICS}


def test_single_session_is_preliminary(tmp_path):
    write_session(tmp_path / "before" / "s1", {"x:1:active": BASE})
    write_session(tmp_path / "after" / "s1", {"x:1:active": {"pass_ms_mean": 0.3}})
    write_session(tmp_path / "after" / "s2", {"x:1:active": {"pass_ms_mean": 0.3}})

    result = compare_module.compare(load(tmp_path / "before"), load(tmp_path / "after"))
    row = rows_of(result, "x:1:active")["pass ms"]

    assert result["invalid"] == []
    assert row["verdict"] == "preliminary" and row["spread"] is None and row["n_before"] == 1
    assert "n/a  preliminary" in compare_module.format_report(result)


def test_revision_change_between_sides_is_informational(tmp_path):
    write_session(tmp_path / "before" / "s1", {"x:1:active": BASE}, commit="a" * 20)
    write_session(tmp_path / "after" / "s1", {"x:1:active": BASE},
                  commit="b" * 20, dirty=True, diff="e" * 64)

    result = compare_module.compare(load(tmp_path / "before"), load(tmp_path / "after"))

    assert result["invalid"] == []
    assert result["notes"][0] == "before revision: aaaaaaaaaaaa [1 session(s)]"
    assert result["notes"][1] == "after revision: bbbbbbbbbbbb+dirty:eeeeeeeeeeee [1 session(s)]"


def test_mixed_revision_inside_side_is_invalid(tmp_path):
    write_session(tmp_path / "before" / "s1", {"x:1:active": BASE}, commit="a" * 20)
    write_session(tmp_path / "before" / "s2", {"x:1:active": BASE}, commit="b" * 20)
    write_session(tmp_path / "after" / "s1", {"x:1:active": BASE})

    result = compare_module.compare(load(tmp_path / "before"), load(tmp_path / "after"))

    assert any("before side mixes revisions" in p for p in result["invalid"])
    assert "stability verdicts withheld" in compare_module.format_report(result)
    assert "within spread" not in compare_module.format_report(result)


def test_incomplete_data_is_invalid(tmp_path):
    write_session(tmp_path / "before" / "s1", {"x:1:active": BASE, "x:1:baseline": BASE})
    write_session(tmp_path / "after" / "s1", {"x:1:active": {"frames": 599}})
    write_session(tmp_path / "after" / "s2", {}, write_results=False)  # series member without results.csv

    result = compare_module.compare(load(tmp_path / "before"), load(tmp_path / "after"))

    assert "after s1: incomplete cases ['x:1:active']" in result["invalid"]
    assert any(p.startswith("after session s2:") and "missing" in p for p in result["invalid"])
    assert any("after series: s2 vs s1 missing ['x:1:active'], extra []" in p for p in result["invalid"])
    assert "case x:1:baseline only in before" in result["invalid"]


def test_empty_report_and_definition_drift_are_invalid(tmp_path):
    (tmp_path / "before" / "s1").mkdir(parents=True)
    (tmp_path / "before" / "s1" / "results.csv").write_text(
        ",".join(FIELDS) + "\n", encoding="utf-8")
    (tmp_path / "before" / "s2").mkdir(parents=True)
    write_session(tmp_path / "before" / "s3", {"x:1:active": BASE})
    write_session(tmp_path / "after" / "s1", {"x:1:active": BASE}, env={"ui_scale": "1.5"})
    write_session(tmp_path / "after" / "s2", {"x:1:active": {**BASE, "scope": "other"}})

    result = compare_module.compare(load(tmp_path / "before"), load(tmp_path / "after"))
    text = compare_module.format_report(result)

    assert "before session s1: results.csv has no cases (empty report)" in result["invalid"]
    assert any(p.startswith("before session s2:") for p in result["invalid"])
    assert "after side: case x:1:active definition differs between sessions" in result["invalid"]
    assert any(p.startswith("CONDITION ui_scale:") and '\"1.5\"' in p for p in result["invalid"])
    assert "stability verdicts withheld" in text


def test_launch_specifics_are_not_conditions(tmp_path):
    write_session(tmp_path / "before" / "s1", {"x:1:active": BASE})
    write_session(tmp_path / "after" / "s1", {"x:1:active": BASE}, env={
        "command_line": "other -savedatafolder=/x -NoWindow", "run": "0002",
        "flexverse_assembly": "/elsewhere/FlexVerse.dll",
    })

    result = compare_module.compare(load(tmp_path / "before"), load(tmp_path / "after"))

    assert result["invalid"] == []
    assert not {"command_line", "run", "flexverse_assembly"} & set(compare_module.CONDITION_KEYS)


def test_zero_baseline_gives_no_percentage(tmp_path):
    write_session(tmp_path / "before" / "s1", {"x:1:active": {"pass_alloc_mean": 0}})
    write_session(tmp_path / "after" / "s1", {"x:1:active": {"pass_alloc_mean": 8}})

    row = rows_of(compare_module.compare(load(tmp_path / "before"), load(tmp_path / "after")),
                  "x:1:active")["pass B"]

    assert row["delta"] == 8 and row["pct"] is None and row["verdict"] == "preliminary"


def test_exit_codes(tmp_path, capsys):
    write_session(tmp_path / "before" / "s1", {"x:1:active": BASE})
    write_session(tmp_path / "after" / "s1", {"x:1:active": BASE})
    write_session(tmp_path / "bad" / "s1", {"x:1:active": {"frames": 1}})

    assert compare_module.main(["compare.py", str(tmp_path / "before"), str(tmp_path / "after")]) == 0
    assert compare_module.main(["compare.py", str(tmp_path / "before"), str(tmp_path / "bad")]) == 2
    assert compare_module.main(["compare.py", str(tmp_path / "before"), "9999"]) == 2
    assert compare_module.main(["compare.py"]) == 2
    assert "stability verdicts withheld" in capsys.readouterr().out
