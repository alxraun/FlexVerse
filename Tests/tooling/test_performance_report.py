# parents: @.frostline/graph/m-pytest-performance.xml
"""Offline checks of Tests/performance_report.py on synthetic BENCH output."""
import csv
import sys
from pathlib import Path

import pytest

TESTS = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(TESTS))
import performance_report  # noqa: E402

SCENARIO = Path("performance/test_synth.csx")


ACTIVE = "synth:1:active"


def bench_stdout(frames, warmup=120, passes=600, event_after="repaint", kind="workload"):
    """Synthetic BENCH output of a baseline/active pair; each case has two passes per frame."""
    phases = (
        [("control", kind, "none")]
        if kind == "control" else
        [("baseline", kind, "baseline"), ("active", kind, "active")]
    )
    lines = []
    for phase, case_kind, variant in phases:
        case_id = f"synth:1:{phase}"
        lines.append(
            f"BENCH_CASE\t{case_id}\t{SCENARIO.as_posix()}\t{case_kind}\t{phase}\t{variant}\t"
            f"synth\t1\tui\t{warmup}\t{frames}\t"
        )
        for frame in range(frames):
            lines.append(f"BENCH_FRAME\t{case_id}\t{frame}\t1.0\t0\t0\t0\t2")
            for pass_index, (event, name, ms, alloc) in enumerate(
                [(8, "layout", 0.02, 500), (7, event_after, 0.03, 700)]
            ):
                lines.append(
                    f"BENCH_PASS\t{case_id}\t{frame}\t{pass_index}\t{event}\t{name}\t"
                    f"{event}\t{name}\t{int(pass_index == 1)}\t5\t{ms}\t{alloc}"
                )
    return "\n".join(lines)


def save_stdout(tmp_path, stdout, name=SCENARIO):
    performance_report.save(stdout, tmp_path, name)


def read(path):
    with path.open(newline="", encoding="utf-8") as stream:
        return list(csv.DictReader(stream))


def test_frame_and_event_statistics(tmp_path):
    save_stdout(tmp_path, bench_stdout(frames=600))

    result = next(r for r in read(tmp_path / "performance" / "results.csv") if r["case_id"] == ACTIVE)
    assert float(result["frame_pass_ms_mean"]) == pytest.approx(0.05)
    assert float(result["frame_pass_alloc_mean"]) == pytest.approx(1200)
    assert float(result["frame_pass_ms_p50"]) == pytest.approx(0.05)
    assert float(result["frame_calls_mean"]) == pytest.approx(10)
    assert result["passes"] == "1200"

    events = [e for e in read(tmp_path / "performance" / "events.csv") if e["case_id"] == ACTIVE]
    assert [e["event_type"] for e in events] == ["layout", "repaint"]
    layout, repaint = events
    assert layout["event"] == "8" and layout["passes"] == "600"
    assert float(layout["pass_ms_mean"]) == pytest.approx(0.02)
    assert float(repaint["pass_alloc_mean"]) == pytest.approx(700)
    assert float(repaint["share"]) == pytest.approx(0.5)
    assert repaint["layout_passes"] == "600" and layout["layout_passes"] == "0"

    metadata = (tmp_path / "performance" / "metadata.json").read_text(encoding="utf-8")
    assert "events.csv" in metadata


def test_incomplete_frames_fail(tmp_path):
    stdout = "\n".join(
        line for line in bench_stdout(frames=600).splitlines()
        if not line.startswith("BENCH_FRAME\tsynth:1:active\t599\t")
    )
    with pytest.raises(pytest.fail.Exception, match="incomplete frames 599/600"):
        save_stdout(tmp_path, stdout)


def test_frame_only_control_has_no_passes(tmp_path):
    stdout = bench_stdout(frames=600, kind="control").splitlines()
    stdout = [line for line in stdout if not line.startswith("BENCH_PASS\t")]
    stdout = [line[:-1] + "0" if line.startswith("BENCH_FRAME\t") else line for line in stdout]
    save_stdout(tmp_path, "\n".join(stdout))

    result = read(tmp_path / "performance" / "results.csv")[0]
    assert result["kind"] == "control" and result["passes"] == "0"
    assert float(result["frame_pass_ms_mean"]) == 0.0
    assert read(tmp_path / "performance" / "events.csv") == []
    assert read(tmp_path / "performance" / "paired.csv") == []


def test_unknown_event_name_is_kept_as_is(tmp_path):
    save_stdout(tmp_path, bench_stdout(frames=600, event_after="Used"))
    events = [e for e in read(tmp_path / "performance" / "events.csv") if e["case_id"] == ACTIVE]
    assert [e["event_type"] for e in events] == ["layout", "Used"]
