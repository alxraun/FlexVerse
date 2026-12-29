---
name: flexverse-xunit
description: Write and run offline FlexVerse xUnit tests.
---

## Offline tests

- Place `*.test.cs` under `Source/FlexVerse.Test/Xunit/<target-project>/`. Keep shared setup in `Fixtures/` and runtime substitutes in `Shims/`.
- Use `flexverse-pytest` for checks that require a running game.

```text
dotnet test [--filter <expression>]
```
