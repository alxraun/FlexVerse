# parents: @.frostline/graph/s-pytest.xml
"""Keep full rwh diagnostics with the Run and show only the game log path by default."""
import json
import re
import shlex
from pathlib import Path

import pytest

# Waylith flushes ERROR and CRIT synchronously. Also recognize older Debug
# builds that wrote structured FlexVerse errors under INFO.
HEADER = re.compile(rb"^\d{4}-\d\d-\d\d \d\d:\d\d:\d\d\.\d{3} +(ERROR|CRIT|INFO) (.*)")
FV_ERROR = re.compile(rb"^\[FlexVerse\] \[\d+\](\[FV\]\[[^\]]+\]\[ERROR\] .*)")


class PlayerLogError(Exception):
    pass


class PlayerLog:
    def __init__(self, path):
        self.path = path
        self.offset = 0
        self.line = 0

    def check(self, phase):
        failures = []
        count = 0
        try:
            with self.path.open("rb") as stream:
                size = stream.seek(0, 2)
                if not size or size < self.offset:
                    raise PlayerLogError(f"{self.path} empty or truncated during {phase}")
                stream.seek(self.offset)
                while stream.tell() < size:
                    raw = stream.readline()
                    if not raw.endswith(b"\n"):
                        break  # Retry a concurrent partial write from its original byte offset.
                    self.offset += len(raw)
                    self.line += 1
                    entry = HEADER.match(raw.rstrip(b"\r\n"))
                    if not entry:
                        continue
                    level, message = entry.groups()
                    fv = FV_ERROR.match(message)
                    if level == b"INFO" and not fv:
                        continue
                    if fv and level != b"CRIT":
                        level, message = b"ERROR", fv[1]  # Ignore the changing frame number.
                    text = message.decode("utf-8", errors="replace")
                    count += 1
                    if count <= 5:
                        failures.append(f"{self.path}:{self.line} {level.decode()} {text[:500]}")
        except OSError as error:
            raise PlayerLogError(f"Cannot read Player.log during {phase}: {error}") from error

        if count > len(failures):
            failures.append(f"{count - len(failures)} more errors in {self.path}")
        if failures:
            raise PlayerLogError(f"{phase}: " + "\n".join(failures))


class Reporting:
    def __init__(self):
        self.logs = []
        self.path = None
        self.failures = []

    @pytest.hookimpl(tryfirst=True)
    def pytest_configure(self, config):
        self.config = config
        self.verbose = config.option.verbose
        self.compact = config.option.verbose < 2 and not config.option.collectonly
        if self.compact:
            config.option.no_header = True
        if self.compact and self.verbose >= 0:
            config.option.verbose = -1

    @pytest.hookimpl(tryfirst=True)
    def pytest_collection_finish(self, session):
        # Keep pytest's native diagnostics for collection errors.
        if self.compact and not session.testsfailed and session.items:
            session.config.option.no_summary = True
            if self.verbose == 1:
                session.config.option.verbose = 1

    def write(self, text):
        if self.path:
            with self.path.open("a", encoding="utf-8") as stream:
                print(text, file=stream)

    def start(self, player, mods):
        self.logs.append((", ".join(mods) or "test", player))
        run_dir = self.config.rootpath / Path(player).parent.parent
        self.path = run_dir / "pytest" / "pytest.log"
        self.path.parent.mkdir(exist_ok=True)
        self.write(f"pytest {pytest.__version__} {shlex.join(self.config.invocation_params.args)}")

    def command(self, args, result, stderr):
        self.write(f"$ rwh {shlex.join(args)}")
        details = dict(result)
        for key in ("stdout", "stderr", "message"):
            value = details.pop(key, None)
            if value:
                self.write(f"{key}: {value}")
        self.write(json.dumps(details, ensure_ascii=False, indent=2))
        if stderr:
            self.write(f"rwh stderr: {stderr}")

    @pytest.hookimpl(wrapper=True)
    def pytest_runtest_makereport(self, item, call):
        report = yield
        self.write(f"{item.nodeid} {report.when} {report.outcome} {report.duration:.3f}s")
        if report.failed:
            self.write(report.longreprtext)
            if self.compact:
                message = str(call.excinfo.value) if call.excinfo else report.longreprtext
                self.failures.append(failure(item, report, message))
        return report

    @pytest.hookimpl(wrapper=True, tryfirst=True)
    def pytest_sessionfinish(self, session):
        yield
        terminal = session.config.pluginmanager.getplugin("terminalreporter")
        if terminal and (self.logs or self.failures):
            terminal.write_line("")
            for message in self.failures:
                terminal.write_line(message, red=True)
            if self.failures and self.logs:
                terminal.write_line("")
            for label, player in self.logs:
                terminal.write_line(f"{label}  {player}" if len(self.logs) > 1 else player)


def failure(item, report, message):
    label = "ERROR" if report.when != "call" else "FAIL"
    path = item.path.relative_to(item.config.rootpath)
    lines = message.removeprefix("SCRIPT_ERROR: System.Exception: ").splitlines()
    first = lines[0] if lines else report.outcome
    if first.startswith(item.path.name + ":"):
        path = path.parent / first.split(" ", 1)[0]
        first = first.partition(" ")[2]
    details = [first, *(line for line in lines[1:] if line.startswith(("Expected:", "Actual:")))]
    return f"{label}  {path}" + "".join(f"\n      {line}" for line in details if line)
