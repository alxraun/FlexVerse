# parents: @.frostline/graph/s-verification.xml
"""Keep full rwh diagnostics with the Run and show the game log path at the end."""
import json
import shlex
from pathlib import Path

import pytest


class Reporting:
    def __init__(self):
        self.logs = []
        self.path = None

    @pytest.hookimpl(tryfirst=True)
    def pytest_configure(self, config):
        self.config = config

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
        return report

    @pytest.hookimpl(wrapper=True, tryfirst=True)
    def pytest_sessionfinish(self, session):
        yield
        terminal = session.config.pluginmanager.getplugin("terminalreporter")
        if terminal and self.logs:
            terminal.write_line("")
            for label, player in self.logs:
                terminal.write_line(f"{label}  {player}" if len(self.logs) > 1 else player)
