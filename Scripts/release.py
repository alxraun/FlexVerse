#!/usr/bin/env python3
"""Build locally and publish a verified GitHub release. NuGet runs on release.published."""
import argparse
import hashlib
import io
import json
import os
import re
import shutil
import subprocess
import sys
import tempfile
import time
import urllib.error
import urllib.request
import xml.etree.ElementTree as ET
from pathlib import Path
from zipfile import BadZipFile, ZipFile, ZIP_DEFLATED

ROOT = Path(__file__).resolve().parents[1]
MOD = ROOT / "Mods/FlexVerse"
REPO = "alxraun/FlexVerse"
NUMBER = r"(?:0|[1-9][0-9]*)"
IDENT = rf"(?:{NUMBER}|[0-9A-Za-z-]*[A-Za-z-][0-9A-Za-z-]*)"
EVIDENCE = "tests.json"
INDEX_ATTEMPTS = 66
INDEX_INTERVAL = 60


def version_arg(value):
    version = value.removeprefix("v")
    if not re.fullmatch(rf"{NUMBER}\.{NUMBER}\.{NUMBER}(?:-{IDENT}(?:\.{IDENT})*)?", version):
        raise argparse.ArgumentTypeError("Expected SemVer without build metadata")
    return version


def require(condition, message):
    if not condition:
        raise ValueError(message)


def output(*args):
    return subprocess.check_output(args, text=True, cwd=ROOT).strip()


def run(*args, env=None):
    subprocess.run(args, cwd=ROOT, check=True, env=env)


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def files(folder, version):
    return folder / f"FlexVerse-{version}.zip", folder / f"FlexVerse.{version}.nupkg"


def evidence(folder, version, sha):
    mod, package = files(folder, version)
    return {
        "version": version,
        "commit": sha,
        "artifacts": {path.name: digest(path) for path in (mod, package)},
    }


def read_evidence(folder):
    try:
        return json.loads((folder / EVIDENCE).read_text())
    except (OSError, ValueError):
        return None


def verify(folder, version):
    mod, package = files(folder, version)
    expected = "".join(f"{digest(p)}  {p.name}\n" for p in (mod, package))
    require((folder / "checksums.txt").read_text() == expected, "Artifact checksum mismatch")
    with ZipFile(mod) as archive, ZipFile(package) as nuget:
        about = ET.fromstring(archive.read("FlexVerse/About/About.xml"))
        require(about.findtext("packageId") == "alx.flexverse", "Wrong Workshop ID")
        require(about.findtext("modVersion") == version, "Wrong Workshop version")
        dll = "FlexVerse/1.7/Assemblies/FlexVerse.dll"
        binaries = [n for n in archive.namelist() if n.lower().endswith((".dll", ".pdb"))]
        require(binaries == [dll], f"Unexpected Workshop binaries {binaries}")
        verify_metadata(nuget, version)
        with tempfile.TemporaryDirectory() as temp:
            reference = nuget.extract("tools/shared/FlexVerse.dll", temp)
            runtime = archive.extract(dll, temp)
            verify_shared_api(reference, runtime)


def verify_shared_api(reference, runtime):
    run("dotnet", "msbuild", "Source/FlexVerse.Package/FlexVerse.Package.csproj",
        "-nologo", "-t:ValidateSharedApi", f"-p:SharedReference={reference}",
        f"-p:SharedRuntime={runtime}")


def verify_metadata(nuget, version):
    metadata = ET.fromstring(nuget.read("FlexVerse.nuspec")).find("{*}metadata")
    require(metadata.findtext("{*}id") == "FlexVerse", "Wrong package ID")
    require(metadata.findtext("{*}version") == version, "Wrong package version")


def build(folder, version, sha):
    folder.mkdir(parents=True, exist_ok=True)
    (folder / EVIDENCE).unlink(missing_ok=True)
    mod, package = files(folder, version)
    with tempfile.TemporaryDirectory(dir=folder) as tmp:
        stage = Path(tmp)
        run("dotnet", "build", "Source/FlexVerse.Package", "-c", "Release",
            f"-p:Version={version}", f"-p:PackageOutputPath={stage}", "-p:NuGetAudit=false")
        # Only authored mod files and the Release DLL enter the player archive.
        about = ET.parse(MOD / "About/About.xml")
        require(about.find("modVersion") is None, "Version must come from the release tag")
        ET.SubElement(about.getroot(), "modVersion").text = version
        ET.indent(about)
        with ZipFile(stage / mod.name, "w", ZIP_DEFLATED) as archive:
            for path in sorted(MOD.rglob("*")):
                rel = path.relative_to(MOD)
                if not path.is_file() or set(rel.parts) & {"Assemblies", "bin", "obj", ".git"}:
                    continue
                if rel.as_posix() == "About/About.xml":
                    archive.writestr("FlexVerse/About/About.xml", ET.tostring(about.getroot(), encoding="utf-8"))
                elif path.suffix.lower() not in {".pdb", ".dll"} and path.name != "PublishedFileId.txt":
                    archive.write(path, "FlexVerse/" + rel.as_posix())
            for notice in ("LICENSE", "THIRD-PARTY-NOTICES.md"):
                archive.write(ROOT / notice, "FlexVerse/" + notice)
            archive.write(ROOT / "Source/FlexVerse/bin/Release/net10.0/FlexVerse.dll",
                          "FlexVerse/1.7/Assemblies/FlexVerse.dll")
        (stage / "checksums.txt").write_text("".join(
            f"{digest(stage / p.name)}  {p.name}\n" for p in (mod, package)))
        (stage / "commit.txt").write_text(sha + "\n")
        verify(stage, version)
        for path in (mod, package, folder / "checksums.txt", folder / "commit.txt"):
            (stage / path.name).replace(path)


def tests(folder, version, live):
    run("dotnet", "test", "-p:NuGetAudit=false", "-v:q")
    env = dict(os.environ, FV_VERSION=version, FV_PACKAGE=str(files(folder, version)[1]))
    args = ["uv", "run", "Scripts/test.py", "--no-window"]
    run(*args, "-m", "distribution", "Tests/distribution",
        *([] if live else ["--ignore=Tests/distribution/test_runtime.py"]), env=env)
    if live:
        # pytest.ini excludes widgets; releases require them and exclude performance.
        run(*args, "-m", "not performance and not distribution", env=env)


def publish(folder, version, sha, draft, resume):
    tag = "v" + version
    gh = ["gh", "release"]
    repo = ["--repo", REPO]
    require(not output("git", "status", "--porcelain"), "Commit changes before publishing")
    require(output("git", "rev-parse", "HEAD") == sha, "HEAD changed")
    main = output("git", "ls-remote", "origin", "refs/heads/main").split()
    require(main == [sha, "refs/heads/main"], "Publish from the current origin/main commit")
    remote = output("git", "ls-remote", "origin", "refs/tags/" + tag)
    if remote:
        require(resume and remote.split()[0] == sha, "Existing tag must match HEAD and use --resume")
    else:
        run("git", "push", "origin", f"{sha}:refs/tags/{tag}")
    query = [*gh, "view", tag, *repo, "--json", "isDraft,assets"]
    if resume and subprocess.run(query, cwd=ROOT, stdout=subprocess.DEVNULL).returncode == 0:
        require(json.loads(output(*query))["isDraft"], "Release already published")
    else:
        run(*gh, "create", tag, *repo, "--verify-tag", "--draft", "--generate-notes",
            *(["--prerelease"] if "-" in version else []))
    paths = [*files(folder, version), folder / "checksums.txt", folder / "commit.txt"]
    assets = {a["name"] for a in json.loads(output(*query))["assets"]}
    for path in paths:
        if path.name not in assets:
            run(*gh, "upload", tag, *repo, path)
    state = json.loads(output(*query))
    require(state["isDraft"], "Release already published")
    require({a["name"] for a in state["assets"]} == {p.name for p in paths}, "Draft files differ")
    with tempfile.TemporaryDirectory() as check:
        run(*gh, "download", tag, *repo, "--dir", check)
        for path in paths:
            require(digest(Path(check) / path.name) == digest(path), f"Draft differs: {path.name}")
    if not draft:
        run(*gh, "edit", tag, *repo, "--draft=false")


def payload(path):
    # The gallery adds a repository signature to the original ZIP.
    with ZipFile(path) as package:
        names = package.namelist()
        require(len(set(names)) == len(names), "Duplicate entries in package")
        return {name: hashlib.sha256(package.read(name)).digest()
                for name in names if name != ".signature.p7s"}


def gallery_payload(name, version):
    url = f"https://api.nuget.org/v3-flatcontainer/flexverse/{version}/{name}".lower()
    for attempt in range(INDEX_ATTEMPTS):
        try:
            with urllib.request.urlopen(url, timeout=30) as response:
                return payload(io.BytesIO(response.read()))
        except urllib.error.HTTPError as exc:
            if exc.code != 404 or attempt == INDEX_ATTEMPTS - 1:
                raise
            time.sleep(INDEX_INTERVAL)


def verify_nuget(version):
    """Verify a published release without a local build, Git state or game."""
    with tempfile.TemporaryDirectory() as tmp:
        folder = Path(tmp)
        _, package = files(folder, version)
        run("gh", "release", "download", "v" + version, "--repo", REPO,
            "--pattern", package.name, "--pattern", "checksums.txt", "--dir", folder)
        checksums = (folder / "checksums.txt").read_text().splitlines()
        require(f"{digest(package)}  {package.name}" in checksums, "Release checksum mismatch")
        with ZipFile(package) as archive:
            verify_metadata(archive, version)
        expected = payload(package)
        require(gallery_payload(package.name, version) == expected, "NuGet payload differs from release")

        for mode in ("shared", "embedded"):
            project = folder / mode
            shutil.copytree(ROOT / "Tests/distribution/fixtures/Consumer", project,
                            ignore=shutil.ignore_patterns("bin", "obj"))
            cache = project / "packages"
            props = [f"-p:RuntimeVersion={version}", "-p:Configuration=Release"]
            if mode == "embedded":
                props.append("-p:FlexVerseEmbedded=true")
            run("dotnet", "restore", project, *props, "--no-http-cache", "--packages", cache,
                "--source", "https://api.nuget.org/v3/index.json")
            restored = cache / "flexverse" / version.lower() / package.name.lower()
            require(payload(restored) == expected, f"Unexpected restored package in {mode}")
            run("dotnet", "build", project, *props, "--no-restore", "-o", project / "bin")
            dlls = {path.name for path in (project / "bin").glob("*.dll")}
            wanted = {"Consumer.dll"}
            if mode == "embedded":
                wanted.add(f"FlexVerse.{version}.dll")
            require(dlls == wanted, f"Unexpected {mode} output: {sorted(dlls)}")
    print(f"Verified FlexVerse {version} from NuGet.org in both delivery modes")


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("version", type=version_arg)
    parser.add_argument("--dry-run", action="store_true", help="Build and verify offline only")
    parser.add_argument("--draft", action="store_true", help="Stop before release.published")
    parser.add_argument("--resume", action="store_true", help="Reuse local artifacts and resume draft")
    parser.add_argument("--verify-nuget", action="store_true", help="Check a published NuGet release")
    args = parser.parse_args(argv)
    if args.verify_nuget:
        if args.dry_run or args.draft or args.resume:
            parser.error("--verify-nuget cannot be combined with other release modes")
        return verify_nuget(args.version)
    if args.dry_run and (args.draft or args.resume):
        parser.error("--dry-run cannot publish or resume")
    version = args.version
    folder = ROOT / "artifacts" / ("v" + version)
    sha = output("git", "rev-parse", "HEAD")
    dirty = bool(output("git", "status", "--porcelain"))
    if not args.dry_run:
        require(not dirty, "Commit changes before publishing")
        require(output("gh", "repo", "view", "--json", "nameWithOwner", "--jq", ".nameWithOwner")
                == REPO, "Wrong repository")
        permission = output("gh", "repo", "view", REPO, "--json", "viewerPermission",
                            "--jq", ".viewerPermission")
        require(permission in {"ADMIN", "MAINTAIN", "WRITE"}, "GitHub release access required")
        remote = output("git", "remote", "get-url", "--push", "origin").removesuffix(".git")
        require(remote in {f"git@github.com:{REPO}", f"https://github.com/{REPO}",
                           f"ssh://git@github.com/{REPO}"}, "Unexpected origin push URL")
        if not args.resume:
            require(not output("git", "ls-remote", "origin", f"refs/tags/v{version}"),
                    "Remote tag exists. Use --resume with the original artifacts.")
    if args.resume:
        require((folder / "commit.txt").read_text().strip() == sha, "Different source revision")
        verify(folder, version)
    else:
        build(folder, version, sha + ("-dirty" if dirty else ""))

    before = evidence(folder, version, sha)
    saved = read_evidence(folder) if args.resume else None
    if saved is not None:
        require(saved == before, "Artifacts changed since verification")
        print("Reusing successful tests for the same commit and artifacts")
    else:
        tests(folder, version, not args.dry_run)
        verify(folder, version)
        require(evidence(folder, version, sha) == before, "Artifacts changed during tests")
        if not args.dry_run:
            require(output("git", "rev-parse", "HEAD") == sha and not output("git", "status", "--porcelain"),
                    "Source changed during tests")
            # Keep successful local tests across interrupted uploads. Never upload this file.
            (folder / EVIDENCE).write_text(json.dumps(before, indent=2, sort_keys=True) + "\n")
    if not args.dry_run:
        publish(folder, version, sha, args.draft, args.resume)
    print(f"Verified {folder}")


if __name__ == "__main__":
    try:
        main()
    except (OSError, ValueError, BadZipFile, ET.ParseError, KeyError, subprocess.CalledProcessError) as exc:
        sys.exit(f"Release failed: {exc}")
