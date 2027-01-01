# parents: @.frostline/graph/s-pytest.xml, @.frostline/graph/m-pytest-performance.xml
"""Collect live C# tests. Start RimWorld lazily, once per contiguous mod set."""
import json
import subprocess
from pathlib import Path

import pytest
import yaml

from reporting import PlayerLog, PlayerLogError, Reporting

ROOT = Path(__file__).resolve().parents[1]
TESTS = ROOT / "Tests"
reporting = Reporting()

#: Directory names under Tests/ that double as pytest markers (pytest.ini).
MARKERS = {
    "compatibility",
    "runtime",
    "performance",
    "widgets",
    "soak",
}
_performance_manifest = None
performance_summaries = []


class RwhError(Exception):
    """An rwh command failed: carries the machine-readable code and message."""


def pytest_configure(config):
    config.pluginmanager.register(reporting, "flexverse-reporting")


def pytest_addoption(parser):
    parser.addoption("--no-window", action="store_true", help="Render without a visible window")


def performance_manifest():
    global _performance_manifest
    if _performance_manifest is None:
        data = yaml.safe_load((ROOT / "rwh.yaml").read_text(encoding="utf-8"))
        hooks = data.setdefault("hooks", {})
        hooks["beforeRun"] = [
            "dotnet build Source/FlexVerse.Test/Explorer/FlexVerse.Test.Explorer.csproj "
            "-c Release -p:NuGetAudit=false --nologo -v q"
        ]
        path = ROOT / ".rwh" / "performance.yaml"
        path.parent.mkdir(exist_ok=True)
        path.write_text(yaml.safe_dump(data, sort_keys=False), encoding="utf-8")
        _performance_manifest = path
    return _performance_manifest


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


def directory_markers(parts):
    """Markers from the directory names under Tests/; nested directories combine."""
    markers = []
    for part in parts:
        if part in MARKERS and part not in markers:
            markers.append(part)
    return tuple(markers)


class Game:
    run = None
    mods = None
    launch = None

    def attach(self, result):
        self.run = result["run"]
        self.player = PlayerLog(ROOT / result["log"])

    def execute(self, script, timeout):
        phase = "startup" if not self.player.offset else "between scenarios"
        self.player.check(phase)
        failures = []
        try:
            result = rwh("exec", "--file", str(script), "--timeout", timeout)
        except RwhError as error:
            failures.append(str(error))

        # Consume errors even when the CSX assertion itself failed.
        try:
            self.player.check(script.name)
        except PlayerLogError as error:
            failures.append(str(error))
        if failures:
            pytest.fail("\n".join(failures), pytrace=False)
        return result

    def ensure(self, mods, no_window, performance=False):
        launch = (mods, no_window, performance)
        try:
            if self.run is not None and self.launch != launch:
                self.stop()
            if self.run is None:
                # rwh rejects concurrent starts. Never adopt an existing Run.
                extras = [arg for mod in mods for arg in ("--with", mod)]
                config = []
                args = ["--"]
                if performance:
                    config = ["--config", str(performance_manifest())]
                else:
                    args.append("-FlexVerseLog")
                if no_window:
                    args.append("-NoWindow")
                result = rwh(
                    "run", *config, "--profile", "test", *extras, *args, mods=mods
                )
                self.attach(result)
                self.mods = mods
                self.launch = launch
                if not result["ready"]:
                    raise RwhError(f"RimWorld run {self.run} never became ready: {result}")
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
            self.launch = None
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
        for marker in directory_markers(parts):
            item.add_marker(marker)
        yield item


class Scenario(pytest.Item):
    def reportinfo(self):
        return self.path, 0, self.name

    def setup(self):
        marker_launch = bool(
            self.get_closest_marker("performance") or self.get_closest_marker("soak")
        )
        game.ensure(
            self.mods,
            self.config.getoption("--no-window"),
            marker_launch,
        )

    def runtest(self):
        try:
            performance_like = bool(
                self.get_closest_marker("performance") or self.get_closest_marker("soak")
            )
            timeout = "300" if performance_like else "120"
            result = game.execute(self.path, timeout)
        except (RwhError, PlayerLogError) as error:
            pytest.fail(str(error), pytrace=False)
        if self.get_closest_marker("performance"):
            from performance_report import save

            performance_summaries.extend(
                save(
                    result["stdout"],
                    reporting.path.parent,
                    self.path.relative_to(TESTS),
                    reporting.write,
                )
            )


def pytest_terminal_summary(terminalreporter):
    if terminalreporter and performance_summaries:
        terminalreporter.write_line("")
        for line in performance_summaries:
            terminalreporter.write_line(line)


@pytest.fixture
def distribution_run(request):
    """Keep the normal runner's ownership and reporting rules for custom profiles."""
    def execute(manifest, script, mods):
        game.stop()
        flags = ["-NoWindow"] if request.config.getoption("--no-window") else []
        result = rwh("run", "--config", str(manifest), "--", *flags, mods=mods)
        game.attach(result)
        try:
            assert result["ready"], result
            return game.execute(script, "120")
        finally:
            game.stop()

    return execute
