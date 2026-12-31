import pytest


@pytest.mark.parametrize("embedded", [False, True], ids=["shared", "embedded"])
def test_consumer(package, consumer, inspect, version, embedded):
    name = "EmbeddedA" if embedded else "SharedConsumer"
    folder = consumer(package, name, embedded) / "Assemblies"
    runtime = f"FlexVerse.{version}" if embedded else "FlexVerse"
    files = {f"{name}.dll"}
    if embedded:
        files.add(f"{runtime}.dll")
    assert {f.name for f in folder.iterdir()} == files
    info = inspect(folder / f"{name}.dll")
    assert [r for r in info["References"] if r.startswith("FlexVerse")] == [runtime]
    assert info["Woven"]
