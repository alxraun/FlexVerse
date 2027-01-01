# parents: @.frostline/graph/m-pytest-performance.xml
"""Persist raw benchmark samples, summaries and paired deltas for the producing Run."""
import csv
import hashlib
import json
import math
import subprocess
from datetime import datetime, timezone
from pathlib import Path

import pytest

ROOT = Path(__file__).resolve().parents[1]
EXPECTED_WARMUP = 120
EXPECTED_FRAMES = 600

SAMPLES_FIELDS = [
    "scenario", "case_id", "workload", "kind", "phase", "variant", "size",
    "frame", "pass", "event", "did_layout", "calls", "ms", "alloc_bytes",
    "event_type", "event_after", "event_after_type",
]
# Control cases measure the boundaries of the measurement itself (empty area, empty
# window, empty FlexVerse root, single Label). They are reported as-is and never
# subtracted from other cases or paired.
CONTROL_KIND = "control"
FRAMES_FIELDS = [
    "scenario", "case_id", "workload", "kind", "phase", "variant", "size",
    "frame", "frame_ms", "gc0", "gc1", "gc2", "passes",
    "pass_ms_sum", "pass_alloc_sum", "calls_sum",
]
RESULT_FIELDS = [
    "scenario", "case_id", "workload", "kind", "phase", "variant", "size",
    "scope", "warmup", "frames", "passes", "passes_per_frame",
    "calls_per_frame", "calls_per_pass",
    "pass_ms_mean", "pass_ms_p50", "pass_ms_p95", "pass_ms_p99",
    "pass_alloc_mean", "pass_alloc_p50", "pass_alloc_p95", "pass_alloc_p99",
    "frame_pass_ms_mean", "frame_pass_ms_p50", "frame_pass_ms_p95", "frame_pass_ms_p99",
    "frame_pass_alloc_mean", "frame_pass_alloc_p50", "frame_pass_alloc_p95",
    "frame_pass_alloc_p99", "frame_calls_mean",
    "frame_ms_mean", "frame_ms_p50", "frame_ms_p95", "frame_ms_p99",
    "frame_alloc_mean", "gc0", "gc1", "gc2", "gc_total",
    "layout_passes", "notes",
]
# UI cost per frame is the sum of the frame's UI passes (all IMGUI events); frame_ms and
# GC stay whole-process. events.csv splits the passes of one case by IMGUI event type.
EVENT_FIELDS = [
    "scenario", "case_id", "workload", "kind", "phase", "variant", "size",
    "event", "event_type", "passes", "passes_per_frame", "share",
    "pass_ms_mean", "pass_ms_p50", "pass_ms_p95", "pass_ms_p99",
    "pass_alloc_mean", "pass_alloc_p95", "layout_passes",
]
PAIRED_FIELDS = [
    "scenario", "workload", "size",
    "baseline_case", "active_case", "baseline_variant", "active_variant",
    "frame_ms_delta_abs", "frame_ms_delta_pct",
    "pass_ms_delta_abs", "pass_ms_delta_pct",
    "pass_alloc_delta_abs", "pass_alloc_delta_pct",
    "frame_alloc_delta_abs", "frame_alloc_delta_pct",
    "gc_total_delta_abs", "gc_total_delta_pct",
    "frame_ms_paired_diff_mean", "frame_ms_paired_diff_p50",
    "frame_ms_paired_diff_p95", "frame_ms_paired_diff_p99",
    "frame_ms_paired_diff_pct",
    "frame_alloc_paired_diff_mean", "frame_alloc_paired_diff_p50",
    "frame_alloc_paired_diff_p95", "frame_alloc_paired_diff_p99",
    "frame_alloc_paired_diff_pct",
]


def git(*args):
    try:
        return subprocess.check_output(
            ["git", *args], cwd=ROOT, text=True, stderr=subprocess.DEVNULL
        ).strip()
    except (OSError, subprocess.CalledProcessError):
        return None


def percentile(values, q):
    if not values:
        return 0.0
    ordered = sorted(values)
    if len(ordered) == 1:
        return ordered[0]
    position = (len(ordered) - 1) * q
    low = int(math.floor(position))
    high = int(math.ceil(position))
    if low == high:
        return ordered[low]
    return ordered[low] * (high - position) + ordered[high] * (position - low)


def stats(values):
    return {
        "mean": sum(values) / len(values) if values else 0.0,
        "p50": percentile(values, 0.50),
        "p95": percentile(values, 0.95),
        "p99": percentile(values, 0.99),
    }


def relative(active, baseline):
    if baseline == 0:
        return 0.0 if active == 0 else None
    return (active - baseline) / baseline * 100.0


def pct(value, signed=True):
    if value is None:
        return "n/a"
    return f"{value:+.1f}%" if signed else f"{value:.1f}%"


def parse(stdout):
    env = {}
    shots = []
    checks = []
    cases = {}
    passes = {}
    frames = {}
    for line in stdout.splitlines():
        if line.startswith("BENCH_ENV\t"):
            parts = line.split("\t", 2)
            if len(parts) == 3 and parts[1] != "scenario":
                env[parts[1]] = parts[2]
        elif line.startswith("BENCH_SHOT\t"):
            parts = line.split("\t")
            if len(parts) == 6:
                shots.append({
                    "label": parts[1],
                    "state": parts[2],
                    "path": parts[3],
                    "width": int(parts[4]),
                    "height": int(parts[5]),
                })
        elif line.startswith("BENCH_CHECK\t"):
            parts = line.split("\t")
            if len(parts) == 6:
                checks.append({
                    "workload": parts[1],
                    "size": int(parts[2]),
                    "kind": parts[3],
                    "detail": parts[4],
                    "screenshots": int(parts[5]),
                })
        elif line.startswith("BENCH_CASE\t"):
            parts = line.split("\t")
            if len(parts) != 12:
                pytest.fail(f"Malformed BENCH_CASE line: {line}", pytrace=False)
            case_id = parts[1]
            if case_id in cases:
                pytest.fail(f"Duplicate benchmark case id: {case_id}", pytrace=False)
            cases[case_id] = {
                "case_id": case_id,
                "scenario": parts[2],
                "kind": parts[3],
                "phase": parts[4],
                "variant": parts[5],
                "workload": parts[6],
                "size": int(parts[7]),
                "scope": parts[8],
                "warmup": int(parts[9]),
                "frames": int(parts[10]),
                "notes": parts[11],
            }
            passes[case_id] = []
            frames[case_id] = []
        elif line.startswith("BENCH_PASS\t"):
            parts = line.split("\t")
            if len(parts) != 12:
                pytest.fail(f"Malformed BENCH_PASS line: {line}", pytrace=False)
            case_id = parts[1]
            if case_id not in passes:
                pytest.fail(f"BENCH_PASS before BENCH_CASE for {case_id}", pytrace=False)
            passes[case_id].append({
                "frame": int(parts[2]),
                "pass": int(parts[3]),
                "event": int(parts[4]),
                "event_type": parts[5],
                "event_after": int(parts[6]),
                "event_after_type": parts[7],
                "did_layout": int(parts[8]),
                "calls": int(parts[9]),
                "ms": float(parts[10]),
                "alloc_bytes": int(parts[11]),
            })
        elif line.startswith("BENCH_FRAME\t"):
            parts = line.split("\t")
            if len(parts) != 8:
                pytest.fail(f"Malformed BENCH_FRAME line: {line}", pytrace=False)
            case_id = parts[1]
            if case_id not in frames:
                pytest.fail(f"BENCH_FRAME before BENCH_CASE for {case_id}", pytrace=False)
            frames[case_id].append({
                "frame": int(parts[2]),
                "frame_ms": float(parts[3]),
                "gc0": int(parts[4]),
                "gc1": int(parts[5]),
                "gc2": int(parts[6]),
                "passes": int(parts[7]),
            })
    return env, shots, checks, cases, passes, frames


def validate(cases, passes, frames):
    if not cases:
        pytest.fail("Missing performance measurements", pytrace=False)
    summaries = {}
    for case_id, case in cases.items():
        expected_frames = case["frames"]
        if case["warmup"] != EXPECTED_WARMUP or expected_frames != EXPECTED_FRAMES:
            pytest.fail(
                f"{case_id}: expected warmup={EXPECTED_WARMUP} frames={EXPECTED_FRAMES}, "
                f"got warmup={case['warmup']} frames={expected_frames}",
                pytrace=False,
            )
        frame_rows = frames[case_id]
        if len(frame_rows) != expected_frames:
            pytest.fail(
                f"{case_id}: incomplete frames {len(frame_rows)}/{expected_frames}",
                pytrace=False,
            )
        ordered_frames = sorted(frame_rows, key=lambda r: r["frame"])
        if [r["frame"] for r in ordered_frames] != list(range(expected_frames)):
            pytest.fail(f"{case_id}: frame indices are incomplete or duplicated", pytrace=False)
        is_control = case["kind"] == CONTROL_KIND
        if is_control and case["phase"] != CONTROL_KIND:
            pytest.fail(f"{case_id}: control cases must use the control phase", pytrace=False)
        passes_by_frame = {}
        for row in passes[case_id]:
            passes_by_frame.setdefault(row["frame"], []).append(row)
            if not math.isfinite(row["ms"]) or row["ms"] < 0:
                pytest.fail(f"{case_id}: invalid pass time {row['ms']}", pytrace=False)
            if row["alloc_bytes"] < 0:
                pytest.fail(f"{case_id}: negative pass allocation", pytrace=False)
            if row["did_layout"] not in (0, 1):
                pytest.fail(f"{case_id}: invalid did_layout value", pytrace=False)
        pass_ms = []
        pass_alloc = []
        pass_calls = []
        passes_by_event = {}
        pass_ms_by_frame = {}
        pass_alloc_by_frame = {}
        pass_calls_by_frame = {}
        layout_passes = 0
        for frame in ordered_frames:
            index = frame["frame"]
            frame_passes = sorted(passes_by_frame.get(index, []), key=lambda r: r["pass"])
            if not frame_passes and not is_control:
                pytest.fail(f"{case_id}: frame {index} has no passes", pytrace=False)
            if frame["passes"] != len(frame_passes):
                pytest.fail(
                    f"{case_id}: frame {index} pass count {frame['passes']} != {len(frame_passes)}",
                    pytrace=False,
                )
            if [p["pass"] for p in frame_passes] != list(range(len(frame_passes))):
                pytest.fail(f"{case_id}: frame {index} pass indices are incomplete", pytrace=False)
            if not math.isfinite(frame["frame_ms"]) or frame["frame_ms"] <= 0:
                pytest.fail(f"{case_id}: invalid frame time {frame['frame_ms']}", pytrace=False)
            if min(frame["gc0"], frame["gc1"], frame["gc2"]) < 0:
                pytest.fail(f"{case_id}: negative GC delta", pytrace=False)
            for row in frame_passes:
                pass_ms.append(row["ms"])
                pass_alloc.append(row["alloc_bytes"])
                pass_calls.append(row["calls"])
                layout_passes += row["did_layout"]
                passes_by_event.setdefault(row["event_type"], []).append(row)
            pass_ms_by_frame[index] = sum(p["ms"] for p in frame_passes)
            pass_alloc_by_frame[index] = sum(p["alloc_bytes"] for p in frame_passes)
            pass_calls_by_frame[index] = sum(p["calls"] for p in frame_passes)

        frame_ms_values = [r["frame_ms"] for r in ordered_frames]
        frame_alloc_values = [pass_alloc_by_frame[i] for i in range(expected_frames)]
        frame_pass_stats = stats(list(pass_ms_by_frame.values()))
        frame_pass_alloc_stats = stats(list(frame_alloc_values))
        frame_calls_stats = stats(list(pass_calls_by_frame.values()))
        pass_stats = stats(pass_ms)
        alloc_stats = stats(pass_alloc)
        frame_stats = stats(frame_ms_values)
        total_passes = len(pass_ms)
        calls_total = sum(pass_calls)
        gc0 = sum(r["gc0"] for r in ordered_frames)
        gc1 = sum(r["gc1"] for r in ordered_frames)
        gc2 = sum(r["gc2"] for r in ordered_frames)
        summary = {
            **case,
            "passes": total_passes,
            "passes_per_frame": total_passes / expected_frames,
            "calls_per_frame": calls_total / expected_frames,
            "calls_per_pass": calls_total / total_passes if total_passes else 0.0,
            "pass_ms_mean": pass_stats["mean"],
            "pass_ms_p50": pass_stats["p50"],
            "pass_ms_p95": pass_stats["p95"],
            "pass_ms_p99": pass_stats["p99"],
            "pass_alloc_mean": alloc_stats["mean"],
            "pass_alloc_p50": alloc_stats["p50"],
            "pass_alloc_p95": alloc_stats["p95"],
            "pass_alloc_p99": alloc_stats["p99"],
            "frame_pass_ms_mean": frame_pass_stats["mean"],
            "frame_pass_ms_p50": frame_pass_stats["p50"],
            "frame_pass_ms_p95": frame_pass_stats["p95"],
            "frame_pass_ms_p99": frame_pass_stats["p99"],
            "frame_pass_alloc_mean": frame_pass_alloc_stats["mean"],
            "frame_pass_alloc_p50": frame_pass_alloc_stats["p50"],
            "frame_pass_alloc_p95": frame_pass_alloc_stats["p95"],
            "frame_pass_alloc_p99": frame_pass_alloc_stats["p99"],
            "frame_calls_mean": frame_calls_stats["mean"],
            "frame_ms_mean": frame_stats["mean"],
            "frame_ms_p50": frame_stats["p50"],
            "frame_ms_p95": frame_stats["p95"],
            "frame_ms_p99": frame_stats["p99"],
            "frame_alloc_mean": sum(frame_alloc_values) / expected_frames,
            "gc0": gc0,
            "gc1": gc1,
            "gc2": gc2,
            "gc_total": gc0 + gc1 + gc2,
            "layout_passes": layout_passes,
            "notes": case["notes"],
            "frame_ms_values": frame_ms_values,
            "frame_alloc_values": frame_alloc_values,
            "pass_ms_by_frame": pass_ms_by_frame,
            "events": [
                {
                    "event": rows[0]["event"],
                    "event_type": rows[0]["event_type"],
                    "passes": len(rows),
                    "passes_per_frame": len(rows) / expected_frames,
                    "share": len(rows) / total_passes,
                    **{
                        f"pass_ms_{k}": v
                        for k, v in stats([r["ms"] for r in rows]).items()
                    },
                    "pass_alloc_mean": stats([r["alloc_bytes"] for r in rows])["mean"],
                    "pass_alloc_p95": stats([r["alloc_bytes"] for r in rows])["p95"],
                    "layout_passes": sum(r["did_layout"] for r in rows),
                }
                for rows in passes_by_event.values()
            ],
        }
        summaries[case_id] = summary
    return summaries


def build_pairs(cases, summaries):
    groups = {}
    for case in cases.values():
        if case["kind"] == CONTROL_KIND:
            continue
        key = (case["scenario"], case["workload"], case["size"])
        groups.setdefault(key, {})
        phase = case["phase"]
        if phase in groups[key]:
            pytest.fail(f"Duplicate {phase} case for {key}", pytrace=False)
        groups[key][phase] = summaries[case["case_id"]]
    pairs = []
    for key, group in groups.items():
        if set(group) != {"baseline", "active"}:
            pytest.fail(
                f"{key}: expected baseline and active cases, got {sorted(group)}",
                pytrace=False,
            )
        baseline = group["baseline"]
        active = group["active"]
        if baseline["kind"] == "comparison":
            if baseline["variant"] != "vanilla" or active["variant"] != "flexverse":
                pytest.fail(
                    f"{key}: comparison variants must be vanilla vs flexverse, "
                    f"got {baseline['variant']} vs {active['variant']}",
                    pytrace=False,
                )
        elif baseline["kind"] != "workload":
            pytest.fail(
                f"{key}: unknown case kind {baseline['kind']}", pytrace=False
            )
        elif baseline["variant"] != "baseline" or active["variant"] != "active":
            pytest.fail(
                f"{key}: workload variants must be baseline vs active, "
                f"got {baseline['variant']} vs {active['variant']}",
                pytrace=False,
            )
        frame_diffs = [
            a - b for a, b in zip(active["frame_ms_values"], baseline["frame_ms_values"])
        ]
        alloc_diffs = [
            a - b for a, b in zip(active["frame_alloc_values"], baseline["frame_alloc_values"])
        ]
        frame_diff = stats(frame_diffs)
        alloc_diff = stats(alloc_diffs)
        row = {
            "scenario": key[0],
            "workload": key[1],
            "size": key[2],
            "baseline_case": baseline["case_id"],
            "active_case": active["case_id"],
            "baseline_variant": baseline["variant"],
            "active_variant": active["variant"],
            "frame_ms_delta_abs": active["frame_ms_mean"] - baseline["frame_ms_mean"],
            "frame_ms_delta_pct": relative(active["frame_ms_mean"], baseline["frame_ms_mean"]),
            "pass_ms_delta_abs": active["pass_ms_mean"] - baseline["pass_ms_mean"],
            "pass_ms_delta_pct": relative(active["pass_ms_mean"], baseline["pass_ms_mean"]),
            "pass_alloc_delta_abs": active["pass_alloc_mean"] - baseline["pass_alloc_mean"],
            "pass_alloc_delta_pct": relative(
                active["pass_alloc_mean"], baseline["pass_alloc_mean"]
            ),
            "frame_alloc_delta_abs": active["frame_alloc_mean"] - baseline["frame_alloc_mean"],
            "frame_alloc_delta_pct": relative(
                active["frame_alloc_mean"], baseline["frame_alloc_mean"]
            ),
            "gc_total_delta_abs": active["gc_total"] - baseline["gc_total"],
            "gc_total_delta_pct": relative(active["gc_total"], baseline["gc_total"]),
            "frame_ms_paired_diff_mean": frame_diff["mean"],
            "frame_ms_paired_diff_p50": frame_diff["p50"],
            "frame_ms_paired_diff_p95": frame_diff["p95"],
            "frame_ms_paired_diff_p99": frame_diff["p99"],
            "frame_ms_paired_diff_pct": relative(
                baseline["frame_ms_mean"] + frame_diff["mean"], baseline["frame_ms_mean"]
            ),
            "frame_alloc_paired_diff_mean": alloc_diff["mean"],
            "frame_alloc_paired_diff_p50": alloc_diff["p50"],
            "frame_alloc_paired_diff_p95": alloc_diff["p95"],
            "frame_alloc_paired_diff_p99": alloc_diff["p99"],
            "frame_alloc_paired_diff_pct": relative(
                baseline["frame_alloc_mean"] + alloc_diff["mean"], baseline["frame_alloc_mean"]
            ),
            "_baseline": baseline,
            "_active": active,
        }
        pairs.append(row)
    pairs.sort(key=lambda r: (r["scenario"], r["workload"], r["size"]))
    return pairs


def append_csv(path, fields, rows):
    exists = path.exists() and path.stat().st_size > 0
    with path.open("a", newline="", encoding="utf-8") as stream:
        writer = csv.DictWriter(stream, fieldnames=fields, extrasaction="ignore")
        if not exists:
            writer.writeheader()
        writer.writerows(rows)


def save(stdout, directory, scenario, log=None):
    env, shots, checks, cases, passes, frames = parse(stdout)
    summaries = validate(cases, passes, frames)
    pairs = build_pairs(cases, summaries)

    for shot in shots:
        candidate = ROOT / shot["path"]
        if not candidate.exists():
            pytest.fail(f"Screenshot evidence is missing: {shot['path']}", pytrace=False)
    if any(case["kind"] == "comparison" for case in cases.values()):
        for workload, size in sorted(
            {
                (case["workload"], case["size"])
                for case in cases.values()
                if case["kind"] == "comparison"
            }
        ):
            matched = [
                check for check in checks
                if check["workload"] == workload and check["size"] == size
                and check["kind"] == "semantic-equivalence"
                and check["detail"] == "verified"
                and check["screenshots"] > 0
            ]
            if not matched:
                pytest.fail(
                    f"{workload} n={size}: missing verified semantic-equivalence evidence",
                    pytrace=False,
                )

    folder = directory / "performance"
    folder.mkdir(parents=True, exist_ok=True)
    run_dir = directory.parent
    player_log = run_dir / "logs" / "Player.log"
    rimworld_version = None
    if player_log.exists():
        with player_log.open(errors="replace") as stream:
            for line in stream:
                if line.startswith("Version:"):
                    rimworld_version = line.split(":", 1)[1].strip()
                    break

    scenario_key = scenario.as_posix()
    sample_rows = []
    frame_rows = []
    result_rows = []
    for case_id in sorted(cases):
        case = summaries[case_id]
        for row in passes[case_id]:
            sample_rows.append({
                "scenario": scenario_key,
                "case_id": case_id,
                "workload": case["workload"],
                "kind": case["kind"],
                "phase": case["phase"],
                "variant": case["variant"],
                "size": case["size"],
                **row,
            })
        for row in frames[case_id]:
            pass_ms_sum = case["pass_ms_by_frame"][row["frame"]]
            pass_alloc_sum = sum(
                p["alloc_bytes"]
                for p in passes[case_id]
                if p["frame"] == row["frame"]
            )
            calls_sum = sum(
                p["calls"] for p in passes[case_id] if p["frame"] == row["frame"]
            )
            frame_rows.append({
                "scenario": scenario_key,
                "case_id": case_id,
                "workload": case["workload"],
                "kind": case["kind"],
                "phase": case["phase"],
                "variant": case["variant"],
                "size": case["size"],
                "frame": row["frame"],
                "frame_ms": row["frame_ms"],
                "gc0": row["gc0"],
                "gc1": row["gc1"],
                "gc2": row["gc2"],
                "passes": row["passes"],
                "pass_ms_sum": pass_ms_sum,
                "pass_alloc_sum": pass_alloc_sum,
                "calls_sum": calls_sum,
            })
        result_rows.append({"scenario": scenario_key, **case})

    paired_rows = [{"scenario": scenario_key, **row} for row in pairs]
    event_rows = [
        {
            "scenario": scenario_key,
            **{key: case[key] for key in ("case_id", "workload", "kind", "phase", "variant", "size")},
            **event,
        }
        for case_id in sorted(cases)
        for case in (summaries[case_id],)
        for event in case["events"]
    ]
    append_csv(folder / "samples.csv", SAMPLES_FIELDS, sample_rows)
    append_csv(folder / "frames.csv", FRAMES_FIELDS, frame_rows)
    append_csv(folder / "events.csv", EVENT_FIELDS, event_rows)
    append_csv(folder / "results.csv", RESULT_FIELDS, result_rows)
    append_csv(folder / "paired.csv", PAIRED_FIELDS, paired_rows)

    metadata_path = folder / "metadata.json"
    if metadata_path.exists():
        metadata = json.loads(metadata_path.read_text(encoding="utf-8"))
    else:
        metadata = {
            "schema": 1,
            "git": {
                "commit": git("rev-parse", "HEAD"),
                "branch": git("rev-parse", "--abbrev-ref", "HEAD"),
                "dirty": bool(git("status", "--porcelain")),
                "dirty_files": [
                    line[2:].strip()
                    for line in (git("status", "--porcelain") or "").splitlines()
                ],
                "diff_sha256": hashlib.sha256(
                    (git("diff", "HEAD") or "").encode("utf-8")
                ).hexdigest(),
            },
            "environment": {},
            "scenarios": {},
            "files": [
                "samples.csv",
                "frames.csv",
                "events.csv",
                "results.csv",
                "paired.csv",
                "metadata.json",
                "summary.txt",
            ],
        }
    metadata["generated_at"] = datetime.now(timezone.utc).isoformat()
    metadata["environment"].update(env)
    if rimworld_version:
        metadata["environment"]["rimworld_version"] = rimworld_version
    metadata["environment"]["run"] = run_dir.name
    metadata["scenarios"][scenario_key] = {
        "cases": [
            {
                key: value for key, value in cases[case_id].items()
            }
            for case_id in sorted(cases)
        ],
        "checks": checks,
        "screenshots": shots,
    }
    metadata_path.write_text(json.dumps(metadata, indent=2) + "\n", encoding="utf-8")

    lines = ["", f"Performance · {scenario.as_posix()}"]
    controls = sorted(
        (summaries[c] for c in summaries if summaries[c]["kind"] == CONTROL_KIND),
        key=lambda r: r["case_id"],
    )
    if controls:
        lines.append("  controls (measurement boundaries, not subtracted):")
        for control in controls:
            lines.append(
                f"    {control['case_id']}  frame p50 {control['frame_ms_p50']:.3f} ms "
                f"(mean {control['frame_ms_mean']:.3f}, p95 {control['frame_ms_p95']:.3f}, "
                f"p99 {control['frame_ms_p99']:.3f}, ~{1000.0 / control['frame_ms_p50']:.1f} fps)  "
                f"pass p50 {control['pass_ms_p50']:.4f} ms "
                f"(mean {control['pass_ms_mean']:.4f}, p95 {control['pass_ms_p95']:.4f})  "
                f"alloc p50 {control['pass_alloc_p50']:.0f} B/pass  "
                f"passes/frame {control['passes_per_frame']:.2f}  "
                f"gc {control['gc_total']}"
            )
    for pair in pairs:
        baseline = pair["_baseline"]
        active = pair["_active"]
        lines.append(
            f"  {pair['workload']} n={pair['size']}  "
            f"frame {baseline['frame_ms_mean']:.3f}→{active['frame_ms_mean']:.3f} ms "
            f"({pct(pair['frame_ms_delta_pct'])}, p95 {baseline['frame_ms_p95']:.3f}→{active['frame_ms_p95']:.3f})  "
            f"pass {baseline['pass_ms_mean']:.3f}→{active['pass_ms_mean']:.3f} ms "
            f"({pct(pair['pass_ms_delta_pct'])})  "
            f"frame UI {baseline['frame_pass_ms_mean']:.3f}→{active['frame_pass_ms_mean']:.3f} ms  "
            f"alloc {baseline['pass_alloc_mean']:.0f}→{active['pass_alloc_mean']:.0f} B/pass "
            f"({pct(pair['pass_alloc_delta_pct'])})  "
            f"gc {baseline['gc_total']}→{active['gc_total']}"
        )
    lines.append(f"  evidence: {folder.relative_to(ROOT) if folder.is_relative_to(ROOT) else folder}")
    summary_path = folder / "summary.txt"
    with summary_path.open("a", encoding="utf-8") as stream:
        if stream.tell() == 0:
            stream.write(
                f"commit {metadata['git']['commit']} dirty={metadata['git']['dirty']}\n"
                f"rimworld {rimworld_version or 'unknown'} "
                f"build {env.get('build.flexverse', 'unknown')} "
                f"resolution {env.get('resolution', 'unknown')}\n"
            )
        stream.write("\n".join(lines) + "\n")
    if log:
        log(f"performance evidence: {folder}")
    return lines
