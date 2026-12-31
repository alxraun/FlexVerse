# parents: @.frostline/graph/s-pytest.xml
"""Incremental checks for RimWorld 1.7 Waylith FileLog records."""
import re
from collections import Counter

# Waylith flushes ERROR and CRIT synchronously. Also recognize older Debug
# builds that wrote structured FlexVerse errors under INFO.
HEADER = re.compile(rb"^\d{4}-\d\d-\d\d \d\d:\d\d:\d\d\.\d{3} +(ERROR|CRIT|INFO) (.*)")
FV_ERROR = re.compile(rb"^\[FlexVerse\] \[\d+\](\[FV\]\[[^\]]+\]\[ERROR\] .*)")
EXPECT = re.compile(r"^\s*// expect-log-error: (.+)$", re.MULTILINE)


class PlayerLogError(Exception):
    pass


class PlayerLog:
    def __init__(self, path):
        self.path = path
        self.offset = 0
        self.line = 0

    def check(self, phase, expected=()):
        pending = Counter(expected)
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
                    if level != b"CRIT" and pending[text]:
                        pending[text] -= 1
                        continue
                    count += 1
                    if count <= 5:
                        failures.append(f"{self.path}:{self.line} {level.decode()} {text[:500]}")
        except OSError as error:
            raise PlayerLogError(f"Cannot read Player.log during {phase}: {error}") from error

        if count > len(failures):
            failures.append(f"{count - len(failures)} more errors in {self.path}")
        failures.extend(f"Missing expected log error: {text}" for text in pending.elements())
        if failures:
            raise PlayerLogError(f"{phase}: " + "\n".join(failures))
