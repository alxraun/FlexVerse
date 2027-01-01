#!/usr/bin/env python3
# parents: @.frostline/graph/m-pytest-performance.xml
"""Compare saved performance reports offline; never starts the game.

Usage:
  uv run Scripts/compare.py BEFORE AFTER

Each side is a Run number (`.rwh/runs/<NNNN>/pytest/performance`), a report directory
(contains results.csv) or a series directory with one report directory per session.
Every case is aggregated over the sessions of its side (mean of session means) and
compared BEFORE -> AFTER: absolute delta, percent for a nonzero base, and the spread
(max - min of session means over both sides). Verdicts: "within spread" when the delta
does not exceed the spread, "differs" otherwise, "preliminary" when either side has a
single session (spread n/a). Revision differences between the sides are informational;
mixed revisions, missing or incomplete sessions, incomplete cases, differing case
definitions or differing environment conditions make the comparison invalid: exit 2
and no stability verdict is printed. Exit 0 for a valid comparison (also when sides
differ): timing has no threshold.
"""
import csv
import json
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
EXPECTED_WARMUP = 120
EXPECTED_FRAMES = 600
# Environment keys that must match for a like-for-like comparison (names as saved by
# Tests/fixtures/benchmark.csx). Launch specifics (command line, assembly paths, run
# number) are excluded on purpose.
CONDITION_KEYS = [
    "rimworld_version", "unity_version", "runtime", "os", "processor_count", "mods",
    "resolution", "prefs_screen_size", "ui_scale", "monitor_refresh_rate_hz",
    "screen_refresh_rate_hz", "application_target_frame_rate", "frame_rate_cap",
    "vsync_count", "build.flexverse", "build.explorer", "flexverse_log_enabled",
    "explorer_open",
]
METRICS = [
    ("pass_ms_mean", "pass ms"),
    ("pass_alloc_mean", "pass B"),
    ("frame_pass_ms_mean", "frame UI ms"),
    ("frame_pass_ms_p95", "frame UI p95 ms"),
    ("frame_pass_ms_p99", "frame UI p99 ms"),
    ("frame_pass_alloc_mean", "frame UI B"),
    ("frame_pass_alloc_p95", "frame UI p95 B"),
    ("frame_pass_alloc_p99", "frame UI p99 B"),
    ("frame_ms_mean", "frame ms"),
    ("gc_total", "gc"),
]
CASE_KEYS = ("scenario", "workload", "kind", "phase", "variant", "size", "scope")
CONTROL_KIND = "control"


class CompareError(Exception):
    """A side cannot be resolved at all."""


def _has_report(path):
    return (path / "results.csv").is_file()


def resolve_sessions(side):
    """Return sorted [(name, report_dir)] for a Run number or a directory.

    Session subdirectories without results.csv are returned too, so that an
    incomplete series is reported instead of silently skipped.
    """
    text = str(side)
    if text.isdigit():
        path = ROOT / ".rwh" / "runs" / text.zfill(4) / "pytest" / "performance"
        if not path.is_dir():
            raise CompareError(f"Run {text}: no performance report at {path}")
        return [(text.zfill(4), path)]
    path = Path(text)
    if not path.is_dir():
        raise CompareError(f"not a directory: {path}")
    if _has_report(path) or not any(d.is_dir() for d in path.iterdir()):
        return [(path.name or ".", path)]
    return sorted((d.name, d) for d in path.iterdir() if d.is_dir())


def _float(value):
    try:
        return float(value)
    except (TypeError, ValueError):
        return None


def _int(value):
    try:
        return int(value)
    except (TypeError, ValueError):
        return None


def load_session(name, report_dir):
    """Read results.csv and metadata.json of one session; collect its own problems."""
    problems = []
    cases = {}
    results_path = report_dir / "results.csv"
    if not results_path.is_file():
        problems.append(f"session {name}: {results_path} is missing")
    else:
        with results_path.open(newline="", encoding="utf-8") as stream:
            for line, row in enumerate(csv.DictReader(stream), start=2):
                case_id = row.get("case_id") or ""
                frames, warmup, passes = (
                    _int(row.get("frames")), _int(row.get("warmup")), _int(row.get("passes"))
                )
                if not case_id or frames is None or warmup is None or passes is None:
                    problems.append(f"session {name}: malformed results.csv line {line}")
                    continue
                if case_id in cases:
                    problems.append(f"session {name}: duplicate case {case_id}")
                cases[case_id] = {
                    **{key: row.get(key, "") or "" for key in CASE_KEYS},
                    "frames": frames,
                    "warmup": warmup,
                    "passes": passes,
                    "values": {metric: _float(row.get(metric)) for metric, _ in METRICS},
                }
        if not cases and not any("malformed" in p for p in problems):
            problems.append(f"session {name}: results.csv has no cases (empty report)")
    metadata_path = report_dir / "metadata.json"
    meta = json.loads(metadata_path.read_text(encoding="utf-8")) if metadata_path.is_file() else {}
    env = {**meta.get("git", {}), **meta.get("environment", {})}
    revision = "unknown"
    if env.get("commit"):
        revision = env["commit"][:12]
        if env.get("dirty"):
            digest = (env.get("diff_sha256") or "nodiff")[:12]
            revision += f"+dirty:{digest}"
    conditions = {key: env.get(key) for key in CONDITION_KEYS}
    return {
        "name": name, "cases": cases, "conditions": conditions,
        "revision": revision, "problems": problems,
    }


def aggregate(sessions):
    """Per case: definition of the first session, per-session metric values."""
    cases = {}
    for session in sessions:
        for case_id, case in session["cases"].items():
            entry = cases.setdefault(
                case_id, {**{key: case[key] for key in CASE_KEYS}, "values": {}}
            )
            for metric, _ in METRICS:
                entry["values"].setdefault(metric, []).append(case["values"][metric])
    return cases


def _mean(values):
    return sum(values) / len(values)


def _pct(delta, base):
    return None if not base else delta / base * 100.0


def compare(before_sessions, after_sessions):
    """Return {"invalid": [...], "notes": [...], "rows": [...], "sides": {...}}."""
    before = aggregate(before_sessions)
    after = aggregate(after_sessions)
    invalid = []
    notes = []
    rows = []
    missing_conditions = set()

    for label, sessions in (("before", before_sessions), ("after", after_sessions)):
        for session in sessions:
            invalid.extend(f"{label} {p}" for p in session["problems"])
            incomplete = sorted(
                case_id for case_id, case in session["cases"].items()
                if case["frames"] != EXPECTED_FRAMES
                or case["warmup"] != EXPECTED_WARMUP
                or (case["kind"] != CONTROL_KIND and case["passes"] == 0)
            )
            if incomplete:
                invalid.append(f"{label} {session['name']}: incomplete cases {incomplete}")
        revisions = sorted({s["revision"] for s in sessions})
        if len(revisions) > 1:
            invalid.append(f"{label} side mixes revisions {revisions}")
        common = set(sessions[0]["cases"])
        for session in sessions[1:]:
            missing, extra = sorted(common - set(session["cases"])), sorted(set(session["cases"]) - common)
            if missing or extra:
                invalid.append(
                    f"{label} series: {session['name']} vs {sessions[0]['name']} "
                    f"missing {missing}, extra {extra}"
                )
        if len(sessions) > 1:
            for case_id in sorted(set.intersection(*(set(s["cases"]) for s in sessions))):
                definitions = {
                    tuple(session["cases"][case_id][key] for key in CASE_KEYS)
                    for session in sessions
                }
                if len(definitions) > 1:
                    invalid.append(
                        f"{label} side: case {case_id} definition differs between sessions"
                    )
        notes.append(f"{label} revision: {', '.join(revisions)} [{len(sessions)} session(s)]")

    keys = set(before_sessions[0]["conditions"]) | set(after_sessions[0]["conditions"])
    for key in sorted(keys):
        b = {json.dumps(s["conditions"].get(key)) for s in before_sessions}
        a = {json.dumps(s["conditions"].get(key)) for s in after_sessions}
        if len(b | a) > 1:
            invalid.append(f"CONDITION {key}: before {sorted(b)} after {sorted(a)}")
        elif b == {"null"}:
            missing_conditions.add(key)
    if missing_conditions:
        notes.append(f"conditions absent in metadata on both sides: {sorted(missing_conditions)}")

    preliminary = len(before_sessions) == 1 or len(after_sessions) == 1
    for case_id in sorted(set(before) | set(after)):
        b, a = before.get(case_id), after.get(case_id)
        if b is None or a is None:
            invalid.append(f"case {case_id} only in {'after' if b is None else 'before'}")
            continue
        if any(b[key] != a[key] for key in CASE_KEYS):
            invalid.append(f"case {case_id}: definition differs between sides")
        for metric, title in METRICS:
            bv = [v for v in b["values"][metric] if v is not None]
            av = [v for v in a["values"][metric] if v is not None]
            if not bv or not av:
                row_verdict = spread = delta = pct = bm = am = None
            else:
                bm, am = _mean(bv), _mean(av)
                delta, pct = am - bm, _pct(am - bm, bm)
                if preliminary:
                    spread, row_verdict = None, "preliminary"
                else:
                    spread = max(max(bv) - min(bv), max(av) - min(av))
                    row_verdict = "within spread" if abs(delta) <= spread else "differs"
            rows.append({
                "case_id": case_id, "metric": title, "n_before": len(bv), "n_after": len(av),
                "before": bm, "after": am, "delta": delta, "pct": pct,
                "spread": spread, "verdict": row_verdict,
            })
    return {
        "invalid": invalid, "notes": notes, "rows": rows,
        "sides": {
            "before": [s["name"] for s in before_sessions],
            "after": [s["name"] for s in after_sessions],
        },
    }


def _fmt(value, digits=3):
    return "n/a" if value is None else f"{value:.{digits}f}"


def format_report(result):
    lines = [
        f"before: {', '.join(result['sides']['before'])}",
        f"after:  {', '.join(result['sides']['after'])}",
        *result["notes"],
    ]
    if result["invalid"]:
        lines.append("invalid:")
        lines.extend(f"  - {problem}" for problem in result["invalid"])
        lines.append("stability verdicts withheld")
    else:
        lines.append("invalid: none")
    lines.append("cases:")
    last = None
    for row in result["rows"]:
        if row["case_id"] != last:
            lines.append(f"  {row['case_id']}")
            last = row["case_id"]
        pct = "n/a" if row["pct"] is None else f"{row['pct']:+.1f}%"
        verdict = "—" if result["invalid"] else (row["verdict"] or "n/a")
        lines.append(
            f"    {row['metric']:<16} {_fmt(row['before']):>12} → {_fmt(row['after']):>12}  "
            f"Δ {_fmt(row['delta']):>12} {pct:>8}  spread {_fmt(row['spread']):>10}  "
            f"{verdict}  (n {row['n_before']}/{row['n_after']})"
        )
    return "\n".join(lines)


def main(argv):
    if len(argv) != 3:
        print(__doc__, file=sys.stderr)
        return 2
    try:
        sides = [
            [load_session(name, path) for name, path in resolve_sessions(side)]
            for side in argv[1:]
        ]
    except CompareError as error:
        print(f"compare: {error}", file=sys.stderr)
        return 2
    result = compare(*sides)
    print(format_report(result))
    return 2 if result["invalid"] else 0


if __name__ == "__main__":
    sys.exit(main(sys.argv))
