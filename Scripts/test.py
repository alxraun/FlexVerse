#!/usr/bin/env python3
# parents: @.frostline/graph/s-pytest.xml
"""Run the live test suite: RimWorldHarness (rwh) starts RimWorld once per mod
set and runs every Tests/**/test_*.csx as one pytest item.

Usage:
  uv run Scripts/test.py [PYTEST ARGS...]     e.g. -m runtime, -k focus, --no-window, -vv

Player.log is checked at startup and around each live scenario. Waylith ERROR
and CRIT records and FlexVerse [ERROR] events fail the test. Warnings are
diagnostic. To require exactly one intentional error, add a line to the CSX
file such as "// expect-log-error: [Verse] exact message". Repeat the line
for repeated errors. FlexVerse expectations start at [FV] without the frame
number. Startup errors and CRIT records cannot be exempted.

The offline xunit suite has no wrapper: it is plain `dotnet test`
(Source/FlexVerse.Test/Xunit). Exit codes: 0 pass, 1 failures,
2 harness did not run (rwh error, build hook failed, no tests collected).
"""
import subprocess
import sys
from pathlib import Path


def main() -> int:
    result = subprocess.run(
        ["uv", "run", "--quiet", "--with", "pytest", "--with", "pyyaml", "pytest", *sys.argv[1:]],
        cwd=Path(__file__).resolve().parents[1],
    )
    return result.returncode if result.returncode in (0, 1) else 2


if __name__ == "__main__":
    sys.exit(main())
