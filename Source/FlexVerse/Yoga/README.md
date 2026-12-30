# Reactor Yoga engine

This directory vendors the pure C# Yoga layout engine from
[microsoft/microsoft-ui-reactor](https://github.com/microsoft/microsoft-ui-reactor)
at commit `f6dc1babdef3c9dd65d95cf82a27db3c6d00dad6` (2026-12-29), path
`src/Reactor/Yoga/`. Reactor's port is synchronized with
[facebook/yoga](https://github.com/facebook/yoga) at commit
`41118bd3a86c637fdb43a90fd596e78375137d0f` (see Reactor's `cgmanifest.json`).

## Vendored upstream files

Copied from `src/Reactor/Yoga/` (10 files, `FlexPanel.cs` excluded):

- `AlgorithmUtils.cs`
- `FlexDirectionHelper.cs`
- `FlexEnums.cs` — public enums moved to `Source/FlexVerse/Yoga/Enums.cs`
- `LayoutResults.cs`
- `YogaAlgorithm.cs`
- `YogaConfig.cs`
- `YogaEnums.cs`
- `YogaNode.cs`
- `YogaStyle.cs`
- `YogaValue.cs` — public value moved to `Source/FlexVerse/Yoga/Length.cs`

`FlexPanel.cs` is intentionally excluded: it is the WinUI hosting adapter and
the only file that pulls Microsoft.UI.Xaml / Windows App SDK dependencies.
No WinUI or Windows App SDK references are used here.

## Current type layout

Engine internals stay in `FlexVerse.Yoga` (`YogaNode`, `YogaConfig`,
`YogaSize`, delegates `YogaMeasureFunc`, `YogaBaselineFunc`,
`YogaMinContentMeasureFunc`, helper internals, plus Yoga-only public options
`YogaErrata`, `YogaExperimentalFeature` and `YogaGutter`).

The widget-facing public Reactor Yoga types are renamed and exposed in the
root `FlexVerse` namespace:

- `Source/FlexVerse/Yoga/Length.cs`: `YogaValue` -> `Length`.
- `Source/FlexVerse/Yoga/Enums.cs`: `YogaUnit` -> `Unit`, `FlexAlign` -> `Align`,
  `FlexJustify` -> `Justify`, `FlexDirection` -> `FlexDirections`,
  `FlexLayoutDirection` -> `Directions`, `FlexPositionType` -> `PositionTypes`,
  `FlexWrap` -> `Wrap`, `YogaDisplay` -> `Displays`,
  `YogaOverflow` -> `Overflows`, `YogaEdge` -> `Edge`,
  `YogaMeasureMode` -> `MeasureMode`.

The former intermediate `Source/FlexVerse/Layout` DSL was removed. There is
one native type per concept, with native enum names and numeric values.
`.Point()` / `.Percent()` authoring syntax is provided by
`Source/FlexVerse/Extensions.cs`.

## Local changes

The layout algorithm and upstream file names are unchanged where retained.
Local adaptations:

- Namespace `Microsoft.UI.Reactor.Layout` replaced with `FlexVerse.Yoga`
  for internals; public renamed types live in root `FlexVerse`.
- Added the Frostline graph header
  `// parents: @.frostline/graph/m-flexbox.xml`.
- Added `#nullable enable` per file and explicit `using` directives (`System`,
  `System.Collections.Generic`, `System.Linq`) because the runtime project
  disables implicit usings and does not enable nullable globally.
- Public engine helpers in `FlexVerse.Yoga` are limited to `YogaNode`,
  `YogaConfig`, `YogaSize`, the measure/baseline delegates, and Yoga-only
  options `YogaErrata`, `YogaExperimentalFeature`, `YogaGutter`; all helper
  types remain `internal`.
- `YogaNode.Direction` is public (dirty-propagating) so the existing
  `Widget.Direction` slot emits the direct Yoga API.
- `YogaNode.SetBorder(Edge, float)` maps `NaN` to `Length.Undefined` instead
  of `Length.Point(NaN)`. The float-only upstream API would otherwise make an
  unset logical border edge count as defined and block fallback to
  physical/shorthand borders, changing existing geometry for `BorderAll` /
  `BorderStart` / etc.
- `YogaNode.SetBorder`, style property accessors and the generator use the
  renamed root types (`Length`, `Edge`, `MeasureMode`, etc.).

## License

- Reactor is licensed under the MIT License (Microsoft Corporation).
- Yoga is licensed under the MIT License (Facebook, Inc. and its affiliates).
- All public layout types in root `FlexVerse` are renamed native Reactor/Yoga
  types and remain under those MIT notices. No ru-ace/Flexbox-derived DSL
  files remain.

Full license texts are preserved in `THIRD-PARTY-NOTICES.md` at the repository
root.
