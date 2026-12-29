// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using System.Linq;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class ColorBoxPaletteScenario : Scenario
    {
        public static new string Description =>
            "A row of palette swatches includes a disabled swatch and shared owner state.";

        [State]
        private Behavior<Color> Selected { get; set; } = Color.white;

        private static readonly Color[] Swatches =
        {
            Color.red,
            Color.green,
            Color.blue,
            Color.yellow,
            Color.magenta,
        };

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content = "Click a palette swatch; the preview follows the accepted color.",
                    MarginBottom = 8f.Point(),
                },
                new View
                {
                    FlexDirection = FlexDirections.Row,
                    FlexWrap = Wrap.Wrap,
                    JustifyContent = Justify.Center,
                    Width = 420f.Point(),
                    Children = new WidgetList(
                        Swatches.Select(color => new ColorBox
                        {
                            Color = Selected,
                            BoxColor = color,
                            ColorSize = 24,
                            ColorPadding = 2,
                            Tooltip = "Adopt this palette color",
                            OnValueChange = (Action<Color>)(v => Selected = v),
                        })
                    ),
                },
                new ColorBox
                {
                    Color = Selected,
                    BoxColor = Color.gray,
                    ColorSize = 24,
                    ColorPadding = 2,
                    Disabled = true,
                    Tooltip = "Disabled swatch ignores clicks",
                    MarginTop = 6f.Point(),
                },
                new View
                {
                    Width = 140f.Point(),
                    Height = 36f.Point(),
                    BackgroundColor = Selected,
                    MarginTop = 8f.Point(),
                },
                new Button
                {
                    Label = "Clear selection",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => Selected.Target = Color.clear),
                },
            ];
    }
}
