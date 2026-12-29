---
name: flexverse-explorer
description: Run the in-game FlexVerse Explorer and author interactive scenarios and showcases.
---

## Explorer

- Pass `-FlexVerseExplorer` to open Explorer at startup. Add `-FlexVerseLog` for Debug logging.

```bash
rwh run -- -FlexVerseExplorer
```

- Under `Source/FlexVerse.Test/Explorer/`, use `Scenarios/` for focused examples and `Showcases/` for complete demos.
- Apply `[Screen]` to the entry widget. Slash-separated path segments define navigation. Set `Order` to control sorting.
- Use `flexverse-pytest` for automated widget checks.

```csharp
ScreenAttribute(string path)
int Order { get; set; }
```
