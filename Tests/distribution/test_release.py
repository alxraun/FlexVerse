import io
import json
from pathlib import Path
from types import SimpleNamespace
from zipfile import ZipFile

import pytest

import release


def test_signed_gallery_payload():
    def archive(content, signed):
        stream = io.BytesIO()
        with ZipFile(stream, "w") as package:
            package.writestr("tools/shared/FlexVerse.dll", content)
            if signed:
                package.writestr(".signature.p7s", b"signature")
        return release.payload(stream)

    expected = archive(b"runtime", False)
    assert expected == archive(b"runtime", True)
    assert expected != archive(b"other", True)


def test_damaged_artifact(tmp_path, version):
    mod, package = release.files(tmp_path, version)
    mod.write_bytes(b"workshop")
    package.write_bytes(b"original")
    (tmp_path / "checksums.txt").write_text("".join(
        f"{release.digest(path)}  {path.name}\n" for path in (mod, package)))
    package.write_bytes(b"damaged")
    with pytest.raises(ValueError, match="checksum"):
        release.verify(tmp_path, version)


@pytest.mark.parametrize("damaged", [True, False])
def test_resume_uploads_only_missing_assets(tmp_path, version, monkeypatch, damaged):
    mod, package = release.files(tmp_path, version)
    for path in [mod, package, tmp_path / "checksums.txt", tmp_path / "commit.txt"]:
        path.write_bytes(b"local")
    remote = {mod.name: b"bad" if damaged else b"local"}
    commands = []

    def output(*args):
        if args[:2] == ("git", "status"):
            return ""
        if args[:2] == ("git", "rev-parse"):
            return "commit"
        if args[:2] == ("git", "ls-remote"):
            return f"commit {args[-1]}"
        assert args[:3] == ("gh", "release", "view")
        return json.dumps({"isDraft": True, "assets": [{"name": name} for name in remote]})

    def run(*args):
        assert args[:2] == ("gh", "release")
        commands.append(args[2])
        if args[2] == "upload":
            assert args[-1].name not in remote
            remote[args[-1].name] = args[-1].read_bytes()
        if args[2] == "download":
            for name, data in remote.items():
                (Path(args[-1]) / name).write_bytes(data)

    monkeypatch.setattr(release, "output", output)
    monkeypatch.setattr(release, "run", run)
    monkeypatch.setattr(release.subprocess, "run", lambda *a, **kw: SimpleNamespace(returncode=0))
    if damaged:
        with pytest.raises(ValueError, match="Draft differs"):
            release.publish(tmp_path, version, "commit", False, True)
    else:
        release.publish(tmp_path, version, "commit", False, True)
    assert commands == ["upload"] * 3 + ["download"] + ([] if damaged else ["edit"])
