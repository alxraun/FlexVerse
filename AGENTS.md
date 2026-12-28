# FlexVerse

FlexVerse is a declarative, reactive modding framework for RimWorld: mod UI and
behavior are described as behavior trees with computed, dependency-tracked
properties (FlexProps) that update widgets automatically instead of imperative
per-frame code. The repo hosts three deliverables: the FlexVerse runtime
framework (Source/FlexVerse), the FlexTools in-game devtools mod, the
FlexVerse.Test mod (Explorer + live test probes), and the verification
pipeline (Scripts/ + Tests/ on RimWorldHarness).

## Build

```
dotnet build
```

## Agent Workspace

`.work/` is the agents' workspace: reference sources, package caches and any
scratch state an agent needs. It is regenerable — never edit its contents as
source, never commit it.

## Reference Sources

Don't guess APIs: read sources at these paths. If a path is missing or empty, decompile/clone it there yourself (ilspycmd, git clone). `.work/references/` is regenerable — never edit, never commit.

| Path | Content |
|---|---|
| `.work/references/rimworld/` | decompiled game assemblies, keyed by game version (current target: 1.7) |
| `.work/references/fody/` | Fody @ 6.9.3 |
| `.work/references/roslyn/` | dotnet/roslyn (shallow HEAD) |

Answer Verse/Unity API questions from decompiled game code, not from memory.

## Verification

```
dotnet test                      # offline xunit suite (Release)
uv run Scripts/test.py           # live suite via RimWorldHarness
```

A manual session with the Explorer: `rwh run` (the default profile in
`rwh.yaml`).

Game, mods, profiles and build hooks are RimWorldHarness configuration
(`rwh.yaml`); live scenarios are `Tests/**/test_*.csx`. See the
`flexverse-testing` skill before touching anything under `Scripts/`, `Tests/`
or `Source/FlexVerse.Test/`.
