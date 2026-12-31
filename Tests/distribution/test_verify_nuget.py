"""Exercise the read-only CLI with local stand-ins for GitHub and the NuGet gallery."""
import io
import shutil
from urllib.error import HTTPError
from zipfile import ZipFile

import pytest

import release


@pytest.mark.parametrize("flag", ["--draft", "--dry-run", "--resume"])
def test_exclusive_mode(flag):
    with pytest.raises(SystemExit) as error:
        release.main(["0.1.0", "--verify-nuget", flag])
    assert error.value.code == 2


@pytest.mark.parametrize("status, retries", [(403, 0), (404, 30)])
def test_gallery_error(monkeypatch, status, retries):
    sleeps = []

    def unavailable(url, timeout):
        raise HTTPError(url, status, "unavailable", {}, None)

    monkeypatch.setattr(release.urllib.request, "urlopen", unavailable)
    monkeypatch.setattr(release.time, "sleep", sleeps.append)
    with pytest.raises(HTTPError) as error:
        release.gallery_payload("FlexVerse.0.1.0.nupkg", "0.1.0")
    assert error.value.code == status
    assert sleeps == [20] * retries


@pytest.mark.parametrize("problem", ["checksum", "version", "gallery", "restore", None])
def test_verification(monkeypatch, tmp_path, package, version, problem):
    real_run = release.run
    feed = tmp_path / "feed"
    feed.mkdir()
    local = shutil.copy2(package, feed)
    builds = []
    sleeps = []

    def download(url, timeout):
        assert url.endswith(f"/flexverse/{version}/{package.name}".lower())
        if not sleeps:
            raise HTTPError(url, 404, "indexing", {}, None)
        stream = io.BytesIO(package.read_bytes())
        with ZipFile(stream, "a") as archive:
            archive.writestr(".signature.p7s", b"signature")
            if problem == "gallery":
                archive.writestr("unexpected", b"modified")
        stream.seek(0)
        return stream

    def run(*args):
        if args[0] == "gh":
            assert args[:6] == ("gh", "release", "download", "v" + version, "--repo", release.REPO)
            folder = args[-1]
            target = folder / package.name
            if problem == "version":
                with ZipFile(target, "w") as archive:
                    archive.writestr("FlexVerse.nuspec", "<package><metadata><id>FlexVerse</id>"
                                     "<version>9.9.9</version></metadata></package>")
            else:
                shutil.copy2(local, target)
            checksum = "bad" if problem == "checksum" else release.digest(target)
            (folder / "checksums.txt").write_text(f"{checksum}  {target.name}\n")
            return
        assert args[0] == "dotnet"
        if args[1] == "restore":
            assert args[-2:] == ("--source", "https://api.nuget.org/v3/index.json")
            cache = args[args.index("--packages") + 1]
            assert not cache.exists()
            real_run(*args[:-1], feed, "--source", release.ROOT / ".work/pkg/nuget/krafs.rimworld.ref/1.7.5041",
                     "-p:DisableTransitiveFrameworkReferenceDownloads=true", "-p:NuGetAudit=false")
            if problem == "restore":
                with ZipFile(cache / "flexverse" / version.lower() / package.name.lower(), "a") as archive:
                    archive.writestr("unexpected", b"modified")
        else:
            assert args[1] == "build"
            builds.append(args[2].name)
            real_run(*args)

    monkeypatch.setattr(release, "run", run)
    monkeypatch.setattr(release, "output", lambda *args: pytest.fail(f"unexpected Git call {args}"))
    monkeypatch.setattr(release.urllib.request, "urlopen", download)
    monkeypatch.setattr(release.time, "sleep", sleeps.append)
    monkeypatch.chdir(tmp_path)
    args = ["v" + version, "--verify-nuget"]
    if problem:
        with pytest.raises(ValueError, match={"checksum": "checksum", "version": "version",
                                              "gallery": "payload", "restore": "restored"}[problem]):
            release.main(args)
        assert not builds
    else:
        release.main(args)
        assert sleeps == [20]
        assert builds == ["shared", "embedded"]
