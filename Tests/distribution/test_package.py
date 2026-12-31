import subprocess
import xml.etree.ElementTree as ET
from pathlib import Path
from zipfile import ZipFile

import pytest
import yaml

import release


def test_mod_ids():
    root = Path(__file__).resolve().parents[2]
    manifest = yaml.safe_load((root / "rwh.yaml").read_text())
    runtime = "alx.flexverse"
    assert manifest["mods"][runtime]["path"] == "Mods/FlexVerse"
    for name in ("FlexVerse", "FlexVerse.Test"):
        about = ET.parse(root / "Mods" / name / "About/About.xml")
        assert about.findtext("packageId") in manifest["profiles"]["test"]
        if name == "FlexVerse":
            assert about.findtext("packageId") == runtime
        else:
            assert runtime in [node.text for node in about.findall("modDependencies/li/packageId")]
            assert runtime in [node.text for node in about.findall("loadAfter/li")]


def test_package(package, version, inspect, tmp_path, workspace):
    with ZipFile(package) as archive:
        names = set(archive.namelist())
        assert {"build/FlexVerse.targets", "build/FlexVerse.Weaving.targets",
                "tasks/FlexVerse.Weaver.dll", "tasks/Mono.Cecil.dll",
                "analyzers/dotnet/cs/FlexVerse.SourceGenerators.dll"} <= names
        assert not any("harmony" in path.lower() or path.startswith(("lib/", "ref/")) for path in names)
        metadata = ET.fromstring(archive.read("FlexVerse.nuspec")).find("{*}metadata")
        assert metadata.findtext("{*}id") == "FlexVerse"
        assert metadata.findtext("{*}version") == version
        assert not metadata.findall(".//{*}dependency")
        for mode, name in [("shared", "FlexVerse"), ("embedded", f"FlexVerse.{version}")]:
            info = inspect(archive.extract(f"tools/{mode}/{name}.dll", tmp_path))
            assert info["Name"] == name
            assert info["Info"] == version
            assert "0Harmony" not in info["References"]
            assert not info["Settings"]
            shared = mode == "shared"
            assert info["IsReference"] == shared
            assert info["ModEntries"] == (["FlexVerse.FlexVerseMod"] if shared else [])
            if shared:
                runtime = inspect(workspace / version / "FlexVerse.dll")
                assert not runtime["IsReference"]
                for field in ("Name", "Version", "Info", "ModEntries", "Settings"):
                    assert runtime[field] == info[field]
                assert "0Harmony" not in runtime["References"]


def test_shared_api_rejects_missing_entry(package, version, workspace, inspector, tmp_path, capfd):
    with ZipFile(package) as archive:
        reference = archive.extract("tools/shared/FlexVerse.dll", tmp_path)
    runtime = workspace / version / "FlexVerse.dll"
    release.verify_shared_api(reference, runtime)
    broken = tmp_path / "FlexVerse.dll"
    subprocess.run(["dotnet", inspector, runtime, "--without-entry", broken], check=True)
    with pytest.raises(subprocess.CalledProcessError):
        release.verify_shared_api(reference, broken)
    diagnostic = capfd.readouterr()
    assert "FlexVerse.FlexVerseMod" in diagnostic.out + diagnostic.err
