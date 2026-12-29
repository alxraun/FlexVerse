# parents: @.frostline/graph/s-pytest.xml
"""Collect live C# tests. Start RimWorld lazily, once per contiguous mod set."""
import json
import subprocess
from pathlib import Path

import pytest
import yaml

from reporting import Reporting

ROOT = Path(__file__).resolve().parents[1]
TESTS = ROOT / "Tests"
reporting = Reporting()

#: Directory names under Tests/ that double as pytest markers (pytest.ini).
MARKERS = {
    "behaviors",
    "compatibility",
    "flexevent",
    "focus",
    "label",
    "layout",
    "widgets",
}


class RwhError(Exception):
    """An rwh command failed: carries the machine-readable code and message."""


def pytest_configure(config):
    config.pluginmanager.register(reporting, "flexverse-reporting")


def pytest_addoption(parser):
    parser.addoption("--no-window", action="store_true", help="Render without a visible window")


def rwh(*args, mods=()):
    proc = subprocess.run(["rwh", "--json", *args], cwd=ROOT, text=True, capture_output=True)
    try:
        result = json.loads(proc.stdout)
    except ValueError:
        result = {"error": "INVALID_RESPONSE", "message": proc.stdout}
    if args[0] == "run" and result.get("log") and result.get("error") != "STAND_BUSY":
        reporting.start(result["log"], mods)
    reporting.command(args, result, proc.stderr)
    if proc.returncode or "error" in result:
        details = result.get("details")
        raise RwhError(" ".join(filter(None, [
            f"{result.get('error')}: {result.get('message', result)}",
            json.dumps(details) if details else "",
            proc.stderr,
        ])).strip())
    return result


def scenario_mods(path):
    relative = path.relative_to(TESTS)
    if relative.parts[0] != "compatibility":
        return ()
    if len(relative.parts) < 3:
        raise pytest.Collector.CollectError(f"{path}: expected compatibility/<packageId>/test_*.csx")
    manifest = TESTS / "compatibility" / relative.parts[1] / "mods.yaml"
    try:
        data = yaml.safe_load(manifest.read_text(encoding="utf-8"))
    except (OSError, yaml.YAMLError) as error:
        raise pytest.Collector.CollectError(f"{manifest}: {error}") from error
    mods = data.get("with") if isinstance(data, dict) else None
    if (not isinstance(mods, list) or not mods or len(data) != 1
            or any(not isinstance(mod, str) or not mod.strip() or mod.startswith("-") for mod in mods)
            or len(set(mods)) != len(mods)):
        raise pytest.Collector.CollectError(f"{manifest}: expected 'with' listing unique package IDs")
    return tuple(mods)


class Game:
    run = None
    mods = None

    def ensure(self, mods, no_window):
        try:
            if self.run is not None and self.mods != mods:
                self.stop()
            if self.run is None:
                # rwh rejects concurrent starts. Never adopt an existing Run.
                extras = [arg for mod in mods for arg in ("--with", mod)]
                mode = ["--", "-NoWindow"] if no_window else []
                result = rwh("run", "--profile", "test", *extras, *mode, mods=mods)
                self.run = result["run"]
                self.mods = mods
                if not result["ready"]:
                    raise RwhError(f"RimWorld run {self.run} never became ready: {result}")
                # Automated runs keep the framework log on: the Explorer mod
                # opts out of the markers for interactive sessions.
                rwh("exec", "--file", str(TESTS / "fixtures" / "automation_log.csx"))
            status = rwh("status")
            if status["run"] != self.run or status["state"] != "running":
                raise RwhError(f"lost RimWorld run {self.run}: {status}")
            for warning in status.get("warnings", []):
                if "requires missing mod" in warning:
                    raise RwhError(warning)
        except RwhError as error:
            # No game, no harness: the whole session is did-not-run (exit 2),
            # never a pile of per-scenario failures.
            pytest.exit(str(error), returncode=2)

    def stop(self):
        if self.run is not None:
            try:
                status = rwh("status")
            except RwhError:
                status = {}
            if status.get("run") == self.run and status.get("state") == "running":
                rwh("stop")
            self.run = None
            reporting.path = None


game = Game()


def pytest_sessionfinish(session):
    try:
        game.stop()
    except RwhError:
        pass


def pytest_collect_file(file_path, parent):
    if file_path.match("test_*.csx"):
        return Script.from_parent(parent, path=file_path)


class Script(pytest.File):
    def collect(self):
        item = Scenario.from_parent(self, name=self.path.stem)
        item.mods = scenario_mods(self.path)
        parts = self.path.relative_to(TESTS).parts[:-1]
        if item.mods:
            item.add_marker("compatibility")
            parts = parts[2:]  # package IDs are not markers
        if parts and parts[0] in MARKERS:
            item.add_marker(parts[0])
        yield item


class Scenario(pytest.Item):
    def reportinfo(self):
        return self.path, 0, self.name

    def setup(self):
        game.ensure(self.mods, self.config.getoption("--no-window"))

    def runtest(self):
        try:
            rwh("exec", "--file", str(self.path), "--timeout", "120")
        except RwhError as error:
            pytest.fail(str(error), pytrace=False)
