---
name: flexverse-explorer
description: Run the in-game FlexVerse Explorer and author interactive scenarios and showcases.
---

## Explorer

- Run the default profile from the repository root.

```bash
rwh run
```

- Under `Source/FlexVerse.Test/Explorer/`, use `Scenarios/` for focused examples and `Showcases/` for complete demos.
- Apply `[Screen]` to the entry widget. Slash-separated path segments define navigation. Set `Order` to control sorting.
- Use `flexverse-pytest` for automated widget checks.

```csharp
ScreenAttribute(string path)
int Order { get; set; }
```
