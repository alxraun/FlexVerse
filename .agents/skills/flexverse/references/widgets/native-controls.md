# RimWorld 1.7 controls

- Use the native row as a single interactive surface. A second clickable parent can also receive the event.
- The owner supplies `Checked`, `Value` or `Color`. Accept changes in `OnValueChange`. A radio proposes `true` only when previously unchecked.
- Set `Paintable` on every participating row. Keep a stable key for each item in reorderable lists.
- `Highlight` and `Panel` render behind their children. The defaults are hover highlight and menu section.
- Use `TextAlign = TextAnchor.UpperLeft` on listing labels. Convert a TaggedString with `.ToString()` before assigning it to a string Behavior.
- HyperlinkWithIcon uses the native link in a loaded game. At the main menu it displays the icon and text without navigation.
- See the Explorer screen `Scenarios/Widgets/Native settings` for a complete owner.

```csharp
new CheckboxRow
{
    Label = "Alerts",
    Checked = Alerts,
    Paintable = true,
    OnValueChange = (Action<bool>)(v => Alerts = v),
}

new RadioRow
{
    Label = "High",
    Checked = Priority.Value == 1,
    OnValueChange = (Action<bool>)(_ => Priority = 1),
}

new Dropdown<int>
{
    Value = Priority,
    Options = new[] { new DropdownOption<int>("Normal", 0), new DropdownOption<int>("High", 1) },
    OnValueChange = (Action<int>)(v => Priority = v),
}

new ThingIcon { Thing = item }
new ThingIcon { ThingDef = ThingDefOf.Steel }
new Highlight { Kind = HighlightKind.Light, Children = new WidgetList { new Label { Content = "Alerts", TextAlign = TextAnchor.UpperLeft } } }
```

## Verse.Widgets mapping

- Grouped by public method name. Overloads share controls. The mapping describes common uses, not parameter parity.

| Verse.Widgets | FlexVerse |
| --- | --- |
| Checkbox, CheckboxDraw | Checkbox with Checked. Disabled suppresses changes |
| CheckboxLabeled, ToggleInvisibleDraggable | CheckboxRow with Label, Checked and Paintable. For a custom surface use InvisibleButton with OnDrag |
| CheckboxLabeledSelectable | SelectableCheckboxRow with independent Selected and OnSelectedChange |
| CheckboxMulti | MultiCheckbox with State (MultiCheckboxState) |
| RadioButton, RadioButtonLabeled | RadioButton, RadioRow |
| ButtonText, CustomButtonText | Button. Compose a View and a backgroundless Button for custom colors and borders |
| ButtonTextSubtle | SubtleButton with optional BarPercent and Highlight |
| ButtonImage, ButtonImageFitted, ButtonImageWithBG | ImageButton with Texture and Mode (Normal, Fitted, WithBackground) |
| ButtonInvisible | InvisibleButton |
| ButtonTextDraggable, ButtonImageDraggable, ButtonInvisibleDraggable | DraggableButton, ImageButton and InvisibleButton with OnDrag |
| BackButtonFor, CloseButtonFor | BackButton, CloseButton. Place with layout |
| Dropdown | Dropdown<T> with Options, Value, Paintable and OnValueChange |
| TextField, TextEntryLabeled | TextField, or compose Label and TextField in a View |
| DelayedTextField, TextArea | DelayedTextField, TextArea. Both accept an optional Label |
| TextFieldNumeric, TextFieldNumericLabeled | NumericField for floats with optional Label |
| TextFieldPercent, TextFieldVector, IntEntry | PercentField, VectorField and IntEntry with optional Label |
| HorizontalSlider, FrequencyHorizontalSlider | HorizontalSlider and FrequencySlider. Compose a Label and round in OnValueChange if needed |
| IntRange, FloatRange, FloatRangeWithTypeIn, QualityRange | IntRangeSlider, FloatRangeSlider with optional AllowTyping, QualityRangeSlider |
| FillableBar, FillableBarLabeled, FillableBarChangeArrows | FillableBar with Value, Label, LabelWidth and ChangeRate |
| DraggableBar | DraggableBar with Value and TargetValue. OnValueChange proposes the target |
| ColorBox, ColorSelector, ColorSelectorIcon | ColorBox with BoxColor, ColorSelector with Colors, ColorSelectorIcon with Icon |
| HSVColorWheel, ColorTemperatureBar, ColorTextfields | HSVColorWheel, ColorTemperatureBar, ColorTextfields |
| Label, LabelCacheHeight | Label with intrinsic measurement |
| LabelFit, LabelEllipses, LongLabel, LabelScrollable | LabelFit, Label with TextWrap = false and TextOverflow = TextOverflowMode.Ellipsis, LongLabel, ScrollableLabel |
| NoneLabel, NoneLabelCenteredVertically, ListSeparator | NoneLabel and ListSeparator. Use layout for centering |
| ThingIcon, DefIcon | ThingIcon with Thing or ThingDef, DefIcon with Def. Optional StuffDef |
| LabelWithIcon, DefLabelWithIcon, HyperlinkWithIcon | LabelWithIcon, DefLabelWithIcon, HyperlinkWithIcon |
| InfoCardButton, InfoCardButtonCentered | InfoCardButton. Supply one of Thing, Def, Hediff, Faction or WorldObject |
| DrawAltRect, DrawHighlightIfMouseover, DrawHighlight, DrawLightHighlight, DrawStrongHighlight, DrawHighlightSelected, DrawTextHighlight | Highlight.Kind (Alternate, Hover, Normal, Light, Strong, Selected, Text) |
| DrawMenuSection, DrawWindowBackground, DrawWindowBackgroundTutor, DrawTitleBG, DrawButtonGraphic, DrawShadowAround | Panel.Kind (Menu, Window, Tutorial, Title, Button, Shadow) |
| DrawOptionBackground, DrawOptionSelected, DrawOptionUnselected | Panel.Kind (SelectedOption or Option) |
| DrawBox, DrawBoxSolid, DrawBoxSolidWithOutline, DrawRectFast | View with BackgroundColor, BorderAll and BorderColor |
| DrawLine, DrawLineHorizontal, DrawLineVertical | Line with normalized Start and End, Thickness and Color |
| DrawAtlas, DrawAtlasWithMaterial | AtlasImage with TextureInstance, optional Material and DrawTop |
| DrawTexturePart, DrawTextureFitted, DrawTextureRotated | TextureRegion with UV, Image with ResizeMode and Rotate |
| DrawNumberOnMap, DrawStringOnMap | MapLabel with string Content at the layout center |
| MouseAttachedLabel, WorldAttachedLabel | AttachedLabel at the screen root. Supply WorldPosition for world coordinates |
| BeginGroup, EndGroup | View with clipping when needed |
| BeginScrollView, EndScrollView, ScrollHorizontal, AdjustRectsForScrollView | ScrollView and Flexbox layout |

## Nonvisual helpers

- Keep Verse utilities for asset queries and conversion. These include CanDrawIconFor, GetIconFor, GetCheckboxTexture, CroppedTerrainTextureRect, ToUVRect and ChangeType.
- WidgetsOnGUI, EnsureMousePositionStackEmpty, ClearLabelCache and ResetSliderDraggingIDs belong to native lifecycle and cache management. Do not add them to the tree.
