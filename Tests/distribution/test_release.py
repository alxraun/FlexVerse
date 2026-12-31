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


@pytest.fixture
def release_run(tmp_path, version, monkeypatch):
    """Run the real CLI selection logic without Git, game processes or network."""
    monkeypatch.setattr(release, "ROOT", tmp_path)
    folder = tmp_path / "artifacts" / ("v" + version)
    calls = []

    def output(*args):
        if args[:2] == ("git", "rev-parse"):
            return "commit"
        if args[:2] in (("git", "status"), ("git", "ls-remote")):
            return ""
        if args[:3] == ("gh", "repo", "view"):
            return release.REPO if "nameWithOwner" in args else "WRITE"
        if args[:3] == ("git", "remote", "get-url"):
            return f"git@github.com:{release.REPO}"
        raise AssertionError(args)

    def build(target, version, sha):
        target.mkdir(parents=True, exist_ok=True)
        for path in release.files(target, version):
            path.write_bytes(b"artifact")
        (target / "commit.txt").write_text(sha)

    def run(*args, **kwargs):
        if args[:2] == ("dotnet", "test"):
            calls.append("xunit")
        elif args[:3] == ("uv", "run", "Scripts/test.py"):
            calls.append(args[args.index("-m") + 1])
        else:
            raise AssertionError(args)

    monkeypatch.setattr(release, "output", output)
    monkeypatch.setattr(release, "build", build)
    monkeypatch.setattr(release, "run", run)
    monkeypatch.setattr(release, "verify", lambda *args: calls.append("verify"))
    monkeypatch.setattr(release, "publish", lambda *args: calls.append("publish"))
    return folder, calls


def test_draft_then_resume(release_run, version):
    folder, calls = release_run
    release.main([version, "--draft"])
    assert calls == ["xunit", "distribution", "not performance and not distribution", "verify", "publish"]
    assert release.read_evidence(folder) == release.evidence(folder, version, "commit")
    calls.clear()
    release.main([version, "--resume"])
    assert calls == ["verify", "publish"]


@pytest.mark.parametrize("record", [None, "incomplete json"])
def test_resume_requires_full_run_without_record(release_run, version, record):
    folder, calls = release_run
    release.main([version, "--dry-run"])
    assert calls == ["xunit", "distribution", "verify"]
    assert not (folder / release.EVIDENCE).exists()
    if record:
        (folder / release.EVIDENCE).write_text(record)
    calls.clear()
    release.main([version, "--resume"])
    assert calls == ["verify", "xunit", "distribution", "not performance and not distribution",
                     "verify", "publish"]


@pytest.mark.parametrize("change", ["commit", "zip", "package", "version"])
def test_resume_refuses_changed_inputs(release_run, version, change):
    folder, calls = release_run
    release.main([version, "--draft"])
    calls.clear()
    if change == "commit":
        (folder / "commit.txt").write_text("other")
    elif change == "version":
        record = release.read_evidence(folder)
        record["version"] = "other"
        (folder / release.EVIDENCE).write_text(json.dumps(record))
    else:
        release.files(folder, version)[int(change == "package")].write_bytes(b"changed")
    with pytest.raises(ValueError, match="Different source revision|changed"):
        release.main([version, "--resume"])
    assert "publish" not in calls


@pytest.mark.parametrize("step", ["tests", "publish"])
def test_only_successful_tests_are_reused(release_run, version, monkeypatch, step):
    folder, calls = release_run

    def fail(*args):
        raise RuntimeError("interrupted")

    with monkeypatch.context() as patch:
        patch.setattr(release, step, fail)
        with pytest.raises(RuntimeError, match="interrupted"):
            release.main([version, "--draft"])
    calls.clear()
    release.main([version, "--resume"])
    assert ("xunit" in calls) == (step == "tests")
    assert calls[-1] == "publish"


def test_new_build_invalidates_old_record_before_failure(tmp_path, version, monkeypatch):
    record = tmp_path / release.EVIDENCE
    record.write_text("{}")
    monkeypatch.setattr(release, "run", lambda *args: pytest.fail("build failed"))
    with pytest.raises(pytest.fail.Exception, match="build failed"):
        release.build(tmp_path, version, "commit")
    assert not record.exists()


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
