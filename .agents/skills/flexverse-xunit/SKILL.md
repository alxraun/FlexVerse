---
name: flexverse-xunit
description: Write, run and filter offline FlexVerse xUnit tests under Source/FlexVerse.Test/Xunit.
---

## Offline tests

- Cover behavior provable without a running game.
- Group tests by target project. Follow the neighboring *.test.cs files.
- Use flexverse-pytest for real frames, text measurement, windows, input or mod integration.
- If only live tests fail, check Unity and Verse integration first.

```text
Source/FlexVerse.Test/Xunit/
  FlexVerse/         runtime
  FlexTools/         devtools
  SourceGenerators/  generators and analyzers
  PropertyWeaver/    weaving
  Fixtures/          shared setup
  Shims/             offline substitutes
```

```bash
dotnet test -c Release
dotnet test -c Release --filter WidgetEngineTests
```
