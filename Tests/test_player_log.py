# parents: @.frostline/graph/s-pytest.xml
"""Check log boundaries and failure policy without a live game."""
import pytest

from player_log import EXPECT, PlayerLog, PlayerLogError

STAMP = "2026-12-31 16:32:41.990 "


@pytest.fixture
def log(tmp_path):
    path = tmp_path / "Player.log"
    path.write_text("=== Waylith log ===\n")
    return PlayerLog(path)


def append(log, entry):
    with log.path.open("a", encoding="utf-8") as stream:
        stream.write(STAMP + entry + "\n")


@pytest.mark.parametrize("entry", [
    "ERROR [Verse] Exception loading Consumer.dll",
    " CRIT [Crash] Unhandled exception",
    "ERROR [Unity] System.NullReferenceException: widget",
    " INFO [FlexVerse] [12][FV][View:Render][ERROR] render.exception VARIABLES: {}",
])
def test_startup_failure_is_consumed(log, entry):
    append(log, entry)
    with pytest.raises(PlayerLogError, match="startup: .*Player.log:2"):
        log.check("startup")
    log.check("next")


def test_diagnostics_are_not_errors(log):
    append(log, " WARN [Verse] Error while handling Exception\n    at Verse.Log.Error(...)")
    append(log, " INFO [Verse] [ERROR] is a string")
    append(log, " INFO [FlexVerse] [12][FV][A:B][DEBUG] test VARIABLES: {k=[ERROR]}")
    log.check("startup")


def test_partial_record_and_utf8_offsets(log):
    append(log, " INFO [Verse] Привет")
    log.check("startup")
    with log.path.open("ab") as stream:
        stream.write((STAMP + "ERROR [Verse] failed").encode())
    log.check("before")
    with log.path.open("ab") as stream:
        stream.write(b" later\r\n")
    with pytest.raises(PlayerLogError, match="Player.log:3 ERROR .*failed later"):
        log.check("after")


def test_expectations_are_exact_and_counted(log):
    expected = EXPECT.findall("// expect-log-error: [Verse] intentional\n")
    append(log, "ERROR [Verse] intentional")
    log.check("expected", expected)
    with pytest.raises(PlayerLogError, match="Missing expected"):
        log.check("absent", expected)
    append(log, "ERROR [Verse] intentional")
    append(log, "ERROR [Verse] intentional")
    append(log, "ERROR [Verse] intentional extra")
    with pytest.raises(PlayerLogError, match="intentional extra"):
        log.check("duplicate", expected)
    log.check("next")


def test_critical_cannot_be_exempted(log):
    append(log, " CRIT [Crash] fatal")
    with pytest.raises(PlayerLogError, match="CRIT"):
        log.check("scenario", ["[Crash] fatal"])


def test_missing_or_truncated_log_fails(log):
    log.check("startup")
    log.path.write_text("")
    with pytest.raises(PlayerLogError, match="truncated"):
        log.check("empty")
    log.path.unlink()
    with pytest.raises(PlayerLogError, match="Cannot read"):
        log.check("missing")


def test_runner_does_not_exempt_startup_or_leak_errors(tmp_path, monkeypatch):
    import conftest as runner

    path = tmp_path / "Player.log"
    path.write_text(STAMP + "ERROR [Verse] startup\n")
    game = runner.Game()
    game.attach({"run": 1, "log": str(path)})
    script = tmp_path / "test_probe.csx"
    script.write_text("// expect-log-error: [Verse] startup\n")
    events = []

    def command(action, argument, *args):
        assert action == "exec"
        if argument == "--file":
            events.append("scenario")
            if len(events) == 1:
                append(game.player, "ERROR [Verse] unexpected")
            return {"stdout": "ok"}

    monkeypatch.setattr(runner, "rwh", command)
    with pytest.raises(PlayerLogError, match="startup: .*Player.log:1"):
        game.execute(script, "120")
    assert not events
    script.write_text("")
    with pytest.raises(pytest.fail.Exception, match="unexpected"):
        game.execute(script, "120")
    assert game.execute(script, "120") == {"stdout": "ok"}


def test_runner_keeps_script_error_and_log(tmp_path, monkeypatch):
    import conftest as runner

    game = runner.Game()
    path = tmp_path / "Player.log"
    path.write_text("=== Waylith log ===\n")
    game.attach({"run": 1, "log": str(path)})
    script = tmp_path / "test_probe.csx"
    script.write_text("")
    calls = []

    def command(action, argument, *args):
        calls.append((action, argument))
        append(game.player, "ERROR [FlexVerse] [9][FV][View:Render][ERROR] render.exception")
        raise runner.RwhError("script failed")

    monkeypatch.setattr(runner, "rwh", command)
    with pytest.raises(pytest.fail.Exception) as error:
        game.execute(script, "120")
    assert calls == [("exec", "--file")]
    assert "script failed" in str(error.value)
    assert "render.exception" in str(error.value)
    game.player.check("next")
