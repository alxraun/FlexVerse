# parents: @.frostline/graph/s-pytest.xml
"""Check Player.log parsing, incremental reads and failure handling without a live game."""
import pytest

from reporting import PlayerLog, PlayerLogError

STAMP = "2026-12-31 16:32:41.990 "


@pytest.fixture
def log(tmp_path):
    path = tmp_path / "Player.log"
    path.write_text("=== Waylith log ===\n")
    return PlayerLog(path)


def append(log, entry):
    with log.path.open("a", encoding="utf-8") as stream:
        stream.write(STAMP + entry + "\n")


def test_only_new_errors_are_reported(log):
    append(log, "ERROR [Verse] Exception loading Consumer.dll")
    append(log, " CRIT [Crash] Unhandled exception")
    with pytest.raises(PlayerLogError, match="startup: .*Player.log:2 ERROR") as failure:
        log.check("startup")
    assert "Player.log:3 CRIT" in str(failure.value)
    log.check("next")
    append(log, " INFO [FlexVerse] [12][FV][View:Render][ERROR] render.exception VARIABLES: {}")
    with pytest.raises(PlayerLogError, match="Player.log:4 ERROR .*render.exception"):
        log.check("scenario")


def test_warnings_and_diagnostics_are_not_errors(log):
    append(log, " WARN [Verse] Error while handling Exception\n    at Verse.Log.Error(...)")
    append(log, " INFO [Verse] [ERROR] is a string")
    append(log, " INFO [FlexVerse] [12][FV][A:B][DEBUG] test VARIABLES: {k=[ERROR]}")
    log.check("startup")


def test_utf8_and_partial_write(log):
    append(log, " INFO [Verse] Привет")
    log.check("startup")
    with log.path.open("ab") as stream:
        stream.write((STAMP + "ERROR [Verse] failed").encode())
    log.check("before")
    with log.path.open("ab") as stream:
        stream.write(b" later\r\n")
    with pytest.raises(PlayerLogError, match="Player.log:3 ERROR .*failed later"):
        log.check("after")


def test_access_errors(log):
    log.check("startup")
    log.path.write_text("")
    with pytest.raises(PlayerLogError, match="truncated"):
        log.check("empty")
    log.path.unlink()
    with pytest.raises(PlayerLogError, match="Cannot read"):
        log.check("missing")
    log.path.mkdir()
    with pytest.raises(PlayerLogError, match="Cannot read"):
        log.check("directory")
