import shutil
from pathlib import Path

import pytest
import yaml

HERE = Path(__file__).parent
ROOT = HERE.parents[1]


@pytest.mark.parametrize("order", ["S", "A", "AC", "CA", "AB", "BA", "SA", "AS", "SAB", "BAS", "upgrade"])
def test_runtime(order, package, alternate, workspace, consumer, distribution_run):
    mods = {}
    if "S" in order or order == "upgrade":
        runtime = alternate if order == "upgrade" else package
        shared = workspace / "Shared"
        shutil.copytree(ROOT / "Mods/FlexVerse/About", shared / "About", dirs_exist_ok=True)
        assemblies = shared / "1.7/Assemblies"
        assemblies.mkdir(parents=True, exist_ok=True)
        runtime_version = runtime.stem.removeprefix("FlexVerse.")
        shutil.copy2(workspace / runtime_version / "FlexVerse.dll", assemblies)
        mods["alx.flexverse"] = {"path": str(shared.relative_to(ROOT))}
    expected = {}
    versions = {}
    for key in ("S" if order == "upgrade" else order):
        source = alternate if key == "B" else package
        name = "SharedConsumer" if key == "S" else "Embedded" + key
        mod = consumer(source, name, key != "S")
        mods["test." + name.lower()] = {"path": str(mod.relative_to(ROOT))}
        expected[name] = "FlexVerse" if key == "S" else source.stem
        actual = runtime if key == "S" else source
        versions[expected[name]] = actual.stem.removeprefix("FlexVerse.")
    manifest = workspace / "profile.yaml"
    manifest.write_text(yaml.safe_dump({"mods": mods, "profiles": {"default": list(mods)}}, sort_keys=False))
    result = distribution_run(manifest, HERE / "test_runtime.csx", tuple(mods))
    lines = result["stdout"].splitlines()
    assert [line for line in lines if line.startswith("binding ")] == [
        f"binding {name} {runtime}" for name, runtime in expected.items()]
    assert sorted(line for line in lines if line.startswith("runtime ")) == sorted(
        f"runtime {name} {version}" for name, version in versions.items())
    assert f"runtimes {len(set(expected.values()))}" in lines
