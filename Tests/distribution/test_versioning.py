import argparse
from pathlib import Path
from zipfile import ZipFile

import pytest

import release


@pytest.mark.parametrize("value", ["0.1.0", "0.1.1", "0.1.0-alpha.1", "0.1.0-alpha.2"])
def test_version(value):
    assert release.version_arg("v" + value) == value


@pytest.mark.parametrize("value", ["1.0", "0.1.0+", "0.1.0+build", "0.1.0-alpha.01", "01.0.0", "0.1.0-"])
def test_invalid_version(value):
    with pytest.raises(argparse.ArgumentTypeError):
        release.version_arg(value)


def test_binding_versions(package, alternate, variant_package, inspect, tmp_path, version):
    major, minor, patch = version.split("-")[0].split(".")
    stable = variant_package(f"{major}.{minor}.{int(patch) + 1}")
    versions = set()
    for path in (package, alternate, stable):
        with ZipFile(path) as archive:
            for name in ("tools/shared/FlexVerse.dll", f"tools/embedded/{path.stem}.dll"):
                info = inspect(archive.extract(name, tmp_path / path.stem))
                assert info["Name"] == Path(name).stem
                assert info["Info"] == path.stem.removeprefix("FlexVerse.")
                if "shared/" in name:
                    versions.add(info["Version"])
                else:
                    assert info["Version"] == info["Info"].split("-")[0] + ".0"
    assert versions == {f"{major}.{minor}.0.0"}
