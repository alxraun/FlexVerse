# FlexVerse

- Describe RimWorld UI and behavior declaratively with behavior trees.

```text
Source/FlexVerse/       Runtime framework
Source/FlexTools/       In-game developer tools
Source/FlexVerse.Test/  Explorer, compiled probes and offline tests
Scripts/ + Tests/       Live verification via RimWorldHarness
```

## Documentation style

- Write all `AGENTS.md` and `SKILL.md` files in concise bullet points.
- Put API signatures in fenced code blocks.

## Workspace and references

- Use `.work/` for reference sources, package caches and scratch files.
- Treat `.work/` as regenerable. Never edit its contents as project source or commit them.
- Verify APIs against source. Answer Verse and Unity questions from decompiled game code.
- Populate missing or empty reference directories with `ilspycmd` or `git clone`. Never edit reference sources.

```text
.work/references/
  rimworld/  Decompiled game assemblies by version (target 1.7)
  fody/      Fody 6.9.3
  roslyn/    dotnet/roslyn (shallow clone of HEAD)
```

## Build and verification

- Configure the game, mods, profiles and build hooks in `rwh.yaml`.
- Put live scenarios in `Tests/**/test_*.csx`.

```bash
dotnet build
dotnet test              # Offline xUnit suite (Release)
uv run Scripts/test.py   # Live pytest suite via RimWorldHarness
rwh run                  # Manual Explorer session (default profile)
```
