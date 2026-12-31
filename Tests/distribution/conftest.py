import json
import os
import shutil
import subprocess
import sys
import tempfile
import xml.etree.ElementTree as ET
from zipfile import ZipFile
from pathlib import Path

import pytest

HERE = Path(__file__).parent
ROOT = HERE.parents[1]
sys.path.insert(0, str(ROOT / "Scripts"))


def pytest_collection_modifyitems(items):
    for item in items:
        if HERE in item.path.parents:
            item.add_marker("distribution")


def build(project, *args):
    subprocess.run(["dotnet", "build", project, "-c", "Release", "-v:q",
                    "-p:NuGetAudit=false", "-p:DisableTransitiveFrameworkReferenceDownloads=true", *args], check=True, cwd=ROOT)


@pytest.fixture(scope="session")
def version():
    return os.getenv("FV_VERSION") or ET.parse(
        ROOT / "Source/MSBuild/FlexVerse.PackageMetadata.props").findtext(".//Version")


@pytest.fixture(scope="session")
def workspace():
    (ROOT / ".work").mkdir(exist_ok=True)
    with tempfile.TemporaryDirectory(dir=ROOT / ".work") as directory:
        yield Path(directory)


@pytest.fixture(scope="session")
def variant_package(workspace):
    def create(version):
        build("Source/FlexVerse.Package", f"-p:Version={version}",
              f"-p:PackageOutputPath={workspace}", "-p:ModName=")
        # Snapshot the woven runtime before the next version reuses bin/Release.
        target = workspace / version / "FlexVerse.dll"
        target.parent.mkdir(exist_ok=True)
        shutil.copy2(ROOT / "Source/FlexVerse/bin/Release/net10.0/FlexVerse.dll", target)
        return workspace / f"FlexVerse.{version}.nupkg"

    return create


@pytest.fixture(scope="session")
def package(version, workspace, variant_package):
    if not os.getenv("FV_PACKAGE"):
        return variant_package(version)
    package = Path(os.environ["FV_PACKAGE"]).resolve()
    with ZipFile(package.parent / f"FlexVerse-{version}.zip") as archive:
        target = workspace / version / "FlexVerse.dll"
        target.parent.mkdir(exist_ok=True)
        target.write_bytes(archive.read("FlexVerse/1.7/Assemblies/FlexVerse.dll"))
    return package


@pytest.fixture(scope="session")
def alternate(version, variant_package):
    line = ".".join(version.split(".")[:2])
    other = f"{line}.0-alpha.2"
    if other == version:
        other = f"{line}.0-alpha.1"
    return variant_package(other)


@pytest.fixture(scope="session")
def inspector(tmp_path_factory):
    project = tmp_path_factory.mktemp("inspect")
    shutil.copytree(HERE / "fixtures/Inspect", project, dirs_exist_ok=True)
    build(project, "--source", ROOT / ".work/pkg/nuget/mono.cecil/0.11.6",
          "--packages", project / "packages")
    return project / "bin/Release/net10.0/Inspect.dll"


@pytest.fixture(scope="session")
def inspect(inspector):
    def read(path):
        return json.loads(subprocess.check_output(["dotnet", inspector, path]))
    return read


@pytest.fixture(scope="session")
def consumer(tmp_path_factory, workspace):
    projects = tmp_path_factory.mktemp("consumers")
    def create(package, name, embedded):
        mod = workspace / name
        if mod.exists():
            return mod
        project = projects / name
        shutil.copytree(HERE / "fixtures/Consumer", project)
        version = package.name.removeprefix("FlexVerse.").removesuffix(".nupkg")
        feed = project / "feed"
        feed.mkdir()
        shutil.copy2(package, feed)
        args = ["--source", feed, "--source", ROOT / ".work/pkg/nuget/krafs.rimworld.ref/1.7.5041",
                "--packages", project / "packages", f"-p:RuntimeVersion={version}",
                f"-p:AssemblyName={name}", "-o", mod / "Assemblies"]
        if embedded:
            args.append("-p:FlexVerseEmbedded=true")
        build(project, *args)
        (mod / "About").mkdir()
        (mod / "About/About.xml").write_text(
            f"<ModMetaData><packageId>test.{name.lower()}</packageId><name>{name}</name>"
            "<author>FlexVerse</author><supportedVersions><li>1.7</li></supportedVersions></ModMetaData>")
        return mod
    return create


# Parameterized by test_runtime.py, never run against the default Explorer profile.
collect_ignore = ["test_runtime.csx"]
